using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.SearchV2;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Search;
using LI.WebApi.Controllers.Version2.Alert;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Implementation.Alert;
using LI.WebApi.Implementation.Search;
using LI.WebApi.Models.Version2.Alert;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using AlertData = LI.Model.BusinessModel.Awareness.AlertData;
using AlertRequest = LI.Model.BusinessModel.Awareness.AlertRequest;
using AlertResponse = LI.Model.BusinessModel.Awareness.AlertResponse;
using NavigationGroup = LI.WebApi.Models.Version1.Search.Navigation.NavigationGroup;

namespace LI.WebApi.Test.Implementation.Alert
{
    /// <summary>
    /// Alerts service test class
    /// </summary>
    [TestClass]
    public class AlertServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertService _target;

        /// <summary>
        /// The alert service proxy mock
        /// </summary>
        private Mock<IAlertServiceProxy> _mockAlertServiceProxy;

        /// <summary>
        /// The mock logging service proxy
        /// </summary>
        private Mock<ITextSearchServiceProxy> _mockTextSearchService;

        /// <summary>
        /// The mock search service
        /// </summary>
        private Mock<ISearchService> _mockSearchService;
        
        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertServiceProxy = new Mock<IAlertServiceProxy>();
            _mockAlertServiceProxy.SetupAllProperties();
            _mockTextSearchService = new Mock<ITextSearchServiceProxy>();
            _mockTextSearchService.SetupAllProperties();
            _mockSearchService = new Mock<ISearchService>();
            _mockSearchService.SetupAllProperties();
            
            var controller = new AlertsV2Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "alerts", new Uri("https://localhost/LIWebApi/alerts"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            apiControllerMockup.Set();
            _target = new AlertService(_mockAlertServiceProxy.Object, _mockTextSearchService.Object, _mockSearchService.Object) { Controller = controller };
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
        /// Scenario: Test "GetAlerts" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetAlertsTest()
        {
            //Arrange
            var response = AlertResponseData;
            _mockAlertServiceProxy.Setup(x => x.GetAlerts(It.IsAny<AlertRequest>())).Returns(response);

            //Act
            var actual = _target.GetAlerts(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
            Assert.AreEqual(response.Alerts.Count, actual.Alerts.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAlerts" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetAlertsWithSearchTextTest()
        {
            //Arrange
            var response = AlertResponseData;
            _mockAlertServiceProxy.Setup(x => x.GetAlerts(It.IsAny<AlertRequest>())).Returns(response);

            //Act
            var actual = _target.GetAlerts(new Models.Version2.Alert.AlertRequest { Q = "recht" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
            Assert.AreEqual(response.Alerts.Count, actual.Alerts.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAlerts" method when no alerts available
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAlertsWithNoResponseTest()
        {
            //Arrange
            _mockAlertServiceProxy.Setup(x => x.GetAlerts(It.IsAny<AlertRequest>()));

            //Act
            var actual = _target.GetAlerts(new Models.Version2.Alert.AlertRequest { Q = "recht" });

            //Assert
            Assert.IsNull(actual);
        }
        
        /// <summary>
        /// Scenario: Test "ReplayAlert" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetAlertReplayWithRowTest()
        {
            //Arrange
            var response = SearchResponseData;
            _mockTextSearchService.Setup(x => x.ReplayAlert(It.IsAny<SearchRequest>())).Returns(response);
            _mockSearchService.Setup(x => x.CreateRequest(It.IsAny<Models.Version1.Search.SearchRequest>())).Returns(new SearchRequest());
            _mockSearchService.Setup(x => x.CreateResponse(It.IsAny<SearchResponse>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(SearchResponseDetail);

            //Act
            var actual = _target.ReplayAlert("b49b0b5c-8142-4859-a058-353f5358e2a2", new AlertReplayRequest() { Start = 0, Rows = 10 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
        }


        /// <summary>
        /// Scenario: Test "ReplayAlert2" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetAlertReplay2Test()
        {
            //Arrange
            var response = SearchResponseData;
            _mockTextSearchService.Setup(x => x.ReplayAlert(It.IsAny<SearchRequest>())).Returns(response);
            _mockSearchService.Setup(x => x.CreateRequest(It.IsAny<Models.Version1.Search.SearchRequest>())).Returns(new SearchRequest());
            _mockSearchService.Setup(x => x.CreateResponse(It.IsAny<SearchResponse>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(SearchResponseDetail);

            //Act
            var actual = _target.ReplayAlert("b49b0b5c-8142-4859-a058-353f5358e2a2", null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchResponseDetail.Count, actual.Count);
            Assert.AreEqual(SearchResponseDetail.Documents.Count, actual.Documents.Count);
            Assert.AreEqual(SearchResponseDetail.NavigationGroups.Count, actual.NavigationGroups.Count);
            Assert.AreEqual(SearchResponseDetail.Documents.ElementAt(0).Id, actual.Documents.ElementAt(0).Id);
            Assert.AreEqual(SearchResponseDetail.Documents.ElementAt(0).Title, actual.Documents.ElementAt(0).Title);
            Assert.AreEqual(SearchResponseDetail.Documents.ElementAt(1).Id, actual.Documents.ElementAt(1).Id);
            Assert.AreEqual(SearchResponseDetail.Documents.ElementAt(1).Title, actual.Documents.ElementAt(1).Title);
            Assert.AreEqual(SearchResponseDetail.AlertMetadata.Name, actual.AlertMetadata.Name);
            Assert.AreEqual(DateTimeHelper.GetUniversalTime(new DateTime(2021, 2, 3, 1, 10, 10)), actual.AlertMetadata.EmailSentOn);
            Assert.AreEqual(SearchResponseDetail.AlertMetadata.SearchType, actual.AlertMetadata.SearchType);
        }

        /// <summary>
        /// Scenario: Test "AuthorizeAlertAccess" method
        /// Expectation: Result should be true .
        /// </summary>
        [TestMethod]
        public void AuthorizeAlertAccessTest()
        {
            //Arrange
            _mockAlertServiceProxy.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.AuthorizeAlertAccess(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "AuthenticateAlertReplay" method
        /// Expectation: Result should be success response .
        /// </summary>
        [TestMethod]
        public void AuthenticateAlertReplayTest()
        {
            //Arrange
            var response = AuthenticateAlertReplayResponse;
            _mockAlertServiceProxy.Setup(x => x.AuthenticateAlertReplay(It.IsAny<AuthenticateAlertReplayRequest>())).Returns(response);

            //Act
            var actual = _target.AuthenticateAlertReplay("b49b0b5c-8142-4859-a058-353f5358e2a2");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Status, actual.Status);
            Assert.AreEqual(response.SearchType, actual.SearchType);
        }


        /// <summary>
        /// Scenario: Test "GetSentAlertView" method
        /// Expectation: Result should be ent alerts viewIds list .
        /// </summary>
        [TestMethod]
        public void GetSentAlertViewsTest()
        {

            //Arrange
            var response = AwarenessSentResponse;
            _mockAlertServiceProxy.Setup(x => x.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(response);

            //Act
            var actual = _target.GetSentAlertViews(1,null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.TotalAwarenessSent, actual.Count);
            Assert.AreEqual(response.SentAlerts.Count, actual.Views.Count);
            Assert.AreEqual(response.SentAlerts.ElementAt(0).Count, actual.Views.ElementAt(0).DocumentCount);
            Assert.AreEqual(response.SentAlerts.ElementAt(0).ViewId, actual.Views.ElementAt(0).Id);
            Assert.AreEqual(response.SentAlerts.ElementAt(1).Count, actual.Views.ElementAt(1).DocumentCount);
            Assert.AreEqual(response.SentAlerts.ElementAt(1).ViewId, actual.Views.ElementAt(1).Id);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert list response data.
        /// </summary>
        /// <value>
        /// The alert list response data.
        /// </value>
        private static AlertResponse AlertResponseData
        {
            get
            {
                var alertListResponse = new AlertResponse
                {
                    Count = 2
                };
                alertListResponse.Alerts.AddRange(AlertItems);
                return alertListResponse;
            }
        }

        /// <summary>
        /// Gets the alert items.
        /// </summary>
        /// <value>
        /// The alert items.
        /// </value>
        private static List<AlertData> AlertItems
        {
            get
            {
                return new List<AlertData>
                    {
                        new AlertData
                            {
                                Id = 1,
                                Name = "abc1",
                                SearchType = "basic search",
                                SearchText = "*",
                                DateCreated = DateTime.UtcNow,
                                TotalEmailSent = 10,
                                Shared = 20,
                                Filters = new List<string>()
                            },
                        new AlertData
                            {
                                Id = 2,
                                Name = "alert-abc",
                                SearchType = "basic search",
                                SearchText = "ab",
                                DateCreated = DateTime.UtcNow,
                                TotalEmailSent = 50,
                                Shared = 0,
                                Filters = new List<string>()
                            }

                    };
            }
        }

        /// <summary>
        /// Gets the search response data.
        /// </summary>
        /// <value>
        /// The search response data.
        /// </value>
        private static SearchResponse SearchResponseData
        {
            get
            {
                var response = new SearchResponse
                {
                    Count = 2,
                };
                response.Documents.Add(new Document
                {
                    Id = "17321931",
                    Title = "Nederlands Juristenblad, Fiscaal recht",
                    Url = "https://localhost/LIWeb/documents/17321931?srcfrm=basic+search&stext=recht&docindex=1"
                }); response.Documents.Add(new Document
                {
                    Id = "17321932",
                    Title = "Nederlands Juristenblad, Fiscaal recht2",
                    Url = "https://localhost/LIWeb/documents/17321932?srcfrm=basic+search&stext=recht2&docindex=1"
                });
                return response;
            }
        }

        /// <summary>
        /// Gets the search response data.
        /// </summary>
        /// <value>
        /// The search response data.
        /// </value>
        private static Models.Version1.Search.SearchResponse SearchResponseDetail
        {
            get
            {
                var response = new Models.Version1.Search.SearchResponse
                {
                    Count = 2,
                    Documents = new List<Models.Version1.Search.Document>(),
                    NavigationGroups = new List<NavigationGroup>(),
                    AlertMetadata = new AlertMetadata()
                };
                response.Documents.Add(new Models.Version1.Search.Document
                {
                    Id = "17321931",
                    Title = "Nederlands Juristenblad, Fiscaal recht",
                    Subtitle = "NJB 2016/572 - 15-03-2016",
                    Url = "https://localhost/LIWeb/documents/17321931?srcfrm=basic+search&stext=recht&docindex=1"
                }); response.Documents.Add(new Models.Version1.Search.Document
                {
                    Id = "17321932",
                    Title = "Nederlands Juristenblad, Fiscaal recht2",
                    Subtitle = "NJB 2016/573 - 16-03-2016",
                    Url = "https://localhost/LIWeb/documents/17321932?srcfrm=basic+search&stext=recht2&docindex=1"
                });
                response.NavigationGroups.AddRange(NavigationList);
                response.AlertMetadata = new AlertMetadata {Name = "abc", SearchType = "basic Search", EmailSentOn = DateTimeHelper.GetUniversalTime(new DateTime(2021, 2, 3, 1, 10, 10))};
                return response;
            }
        }

        /// <summary>
        /// Gets the navigation list.
        /// </summary>
        /// <value>
        /// The navigation list.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.WebApi.Models.Version1.Search.Navigation.NavigationItem.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Algemeen")]
        private static List<NavigationGroup> NavigationList
        {
            get
            {
                return new List<NavigationGroup>
                    {
                        new NavigationGroup
                            {
                                Field = "Publisher",
                                Navigations = new List<Models.Version1.Search.Navigation.NavigationItem>
                                    {
                                        new Models.Version1.Search.Navigation.NavigationItem
                                            {
                                                Count = 2,
                                                Text = "BJU",
                                                Filter = "BJU"
                                            }
                                    }
                            },
                            new NavigationGroup
                            {
                                Field = "Source_HF",
                                Navigations = new List<Models.Version1.Search.Navigation.NavigationItem>
                                    {
                                        new Models.Version1.Search.Navigation.NavigationItem
                                            {
                                                Count = 1,
                                                Text = "Legal Intelligence",
                                                Filter = "0|100_Intern"
                                            }
                                    }
                            }
                            ,
                            new NavigationGroup
                            {
                                Field = "LawArea",
                                Navigations = new List<Models.Version1.Search.Navigation.NavigationItem>
                                    {
                                        new Models.Version1.Search.Navigation.NavigationItem
                                            {
                                                Count = 1,
                                                Text = "Algemeen",
                                                Filter = "Algemeen"
                                            }
                                    }
                            }
                    };
            }
        }
        
        /// <summary>
        /// Gets the authenticate alert replay response.
        /// </summary>
        /// <value>
        /// The authenticate alert replay response.
        /// </value>
        private static AuthenticateAlertReplayResponse AuthenticateAlertReplayResponse
        {
            get
            {
                var response = new AuthenticateAlertReplayResponse()
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.Basic
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the authenticate alert replay response.
        /// </summary>
        /// <value>
        /// The authenticate alert replay response.
        /// </value>
        private static AwarenessSentResponse AwarenessSentResponse
        {
            get
            {
                var response = new AwarenessSentResponse()
                {
                    TotalAwarenessSent = 2,
                };
                response.SentAlerts.AddRange(new List<SentAlert>()
                    {
                        new SentAlert() { Count = 10, ViewId = "b49b0b5c-8142-4859-a058-353f5358e2a2", TimeSent = DateTime.UtcNow, ReplayAlertUrl = "" },
                        new SentAlert() { Count = 20, ViewId = "d4eb3cdb-ec1b-44a4-aeb0-9790a4ce05e9", TimeSent = DateTime.UtcNow, ReplayAlertUrl = "" }
                    });
                return response;
            }
        }

        #endregion
    }
}
