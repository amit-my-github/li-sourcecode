using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using LI.WebApi.Controllers.Version2.Alert;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Implementation.Alert;
using LI.WebApi.Models.Version1.Search.Navigation;
using LI.WebApi.Models.Version2.Alert;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web.Http.Results;
using AlertData = LI.WebApi.Models.Version2.Alert.AlertData;
using AlertRequest = LI.WebApi.Models.Version2.Alert.AlertRequest;
using AlertResponse = LI.WebApi.Models.Version2.Alert.AlertResponse;
using Document = LI.WebApi.Models.Version1.Search.Document;

namespace LI.WebApi.Test.Controllers.Version2.Alert
{
    /// <summary>
    /// Alerts  controller test class
    /// </summary>
    [TestClass]
    public class AlertsV2ControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private AlertsV2Controller _target;

        /// <summary>
        /// The mock alert service
        /// </summary>
        private Mock<IAlertService> _mockAlertService;
        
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
            _mockAlertService = new Mock<IAlertService>();
            _target = new AlertsV2Controller
            {
                AlertService = _mockAlertService.Object
            };
            var apiControllerMockup = new ApiControllerMockup<AlertsV2Controller>(_target, "alerts", new Uri("https://localhost/LIWebApi/alerts"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.TaxIntelligence);
            apiControllerMockup.Set();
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
        /// Scenario: Test "Get" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetAlertNullTest()
        {
            //Arrange
            var response = AlertResponseDataWithSearchText;
            _mockAlertService.Setup(x => x.GetAlerts(null)).Returns(AlertResponseDataWithSearchText);

            //Act
            var actual = _target.Get(null);
            var contentResult = actual as OkNegotiatedContentResult<AlertResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Alerts.Count, contentResult.Content.Alerts.Count);
            Assert.AreEqual(response.Alerts.ElementAt(0).Id, contentResult.Content.Alerts.ElementAt(0).Id);
            Assert.AreEqual(response.Alerts.ElementAt(0).Name, contentResult.Content.Alerts.ElementAt(0).Name);
            Assert.AreEqual(response.Alerts.ElementAt(1).Id, contentResult.Content.Alerts.ElementAt(1).Id);
            Assert.AreEqual(response.Alerts.ElementAt(1).Name, contentResult.Content.Alerts.ElementAt(1).Name);
        }

        
        /// <summary>
        /// Scenario: Test "GetAlert" method with searchtext
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetAlertWithSearchTextTest()
        {
            //Arrange
            var response = AlertResponseDataWithSearchText;
            _mockAlertService.Setup(x => x.GetAlerts(It.IsAny<AlertRequest>())).Returns(AlertResponseDataWithSearchText);

            //Act
            var actual = _target.Get(AlertRequest);
            var contentResult = actual as OkNegotiatedContentResult<AlertResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Alerts.Count, contentResult.Content.Alerts.Count);
            Assert.AreEqual(response.Alerts.ElementAt(0).Id, contentResult.Content.Alerts.ElementAt(0).Id);
            Assert.AreEqual(response.Alerts.ElementAt(0).Name, contentResult.Content.Alerts.ElementAt(0).Name);
            Assert.AreEqual(response.Alerts.ElementAt(1).Id, contentResult.Content.Alerts.ElementAt(1).Id);
            Assert.AreEqual(response.Alerts.ElementAt(1).Name, contentResult.Content.Alerts.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test "GetViewIds" method with null request
        /// Expectation: Result should be all view ids of sent alerts.
        /// </summary>
        [TestMethod]
        public void GetViewIdsTest()
        {
            //Arrange
            var response = AlertViewsResponseData;
            const int alertId = 1;
            _mockAlertService.Setup(x => x.GetSentAlertViews(It.IsAny<int>(), It.IsAny<AlertViewsRequest>())).Returns(response);
            _mockAlertService.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetViewIds(alertId, null);
            var contentResult = actual as OkNegotiatedContentResult<AlertViewsResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Views.Count, contentResult.Content.Views.Count);
            Assert.AreEqual(response.Views.ElementAt(0).Id, contentResult.Content.Views.ElementAt(0).Id);
            Assert.AreEqual(response.Views.ElementAt(0).EmailSentOn, contentResult.Content.Views.ElementAt(0).EmailSentOn);
            Assert.AreEqual(response.Views.ElementAt(1).Id, contentResult.Content.Views.ElementAt(1).Id);
            Assert.AreEqual(response.Views.ElementAt(1).EmailSentOn, contentResult.Content.Views.ElementAt(1).EmailSentOn);
        }

        /// <summary>
        /// Scenario: Test "GetViewIds" method with fix start and rows
        /// Expectation: Result should be last sent alert's view ids to depends on pagesize.
        /// </summary>
        [TestMethod]
        public void GetViewIdsTestWithPageSizeAndStartRows()
        {
            //Arrange
            var response = AlertViewsResponseData;
            const int alertId = 1;
            _mockAlertService.Setup(x => x.GetSentAlertViews(It.IsAny<int>(), It.IsAny<AlertViewsRequest>())).Returns(response);
            _mockAlertService.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetViewIds(alertId, AlertViewsRequest);
            var contentResult = actual as OkNegotiatedContentResult<AlertViewsResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Views.Count, contentResult.Content.Views.Count);
            Assert.AreEqual(response.Views.ElementAt(0).Id, contentResult.Content.Views.ElementAt(0).Id);
            Assert.AreEqual(response.Views.ElementAt(0).EmailSentOn, contentResult.Content.Views.ElementAt(0).EmailSentOn);
            Assert.AreEqual(response.Views.ElementAt(1).Id, contentResult.Content.Views.ElementAt(1).Id);
            Assert.AreEqual(response.Views.ElementAt(1).EmailSentOn, contentResult.Content.Views.ElementAt(1).EmailSentOn);
        }

        /// <summary>
        /// Scenario: Test "GetViewIds" method with fix start and rows
        /// Expectation: Result should be unauthorize access.
        /// </summary>
        [TestMethod]
        public void GetViewIdsUnauthorizedTest()
        {
            //Arrange
            const int alertId = 1;
            _mockAlertService.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetViewIds(alertId, AlertViewsRequest);
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(HttpStatusCode.Unauthorized, contentResult.Response.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "GetReplayAlert" method with null request
        /// Expectation: Result should be sent documents and navigation groups to default rows.
        /// </summary>
        [TestMethod]
        public void GetReplayAlertTest()
        {
            //Arrange
            var response = SearchResponseData;
            const string viewId = "b49b0b5c-8142-4859-a058-353f5358e2a2";
            _mockAlertService.Setup(x => x.ReplayAlert(It.IsAny<string>(), It.IsAny<AlertReplayRequest>())).Returns(response);
            _mockAlertService.Setup(x => x.AuthenticateAlertReplay(It.IsAny<string>())).Returns(AuthReplayResponse);
            
            //Act
            var actual = _target.GetReplayAlert(viewId, null);
            var contentResult = actual as OkNegotiatedContentResult<Models.Version1.Search.SearchResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Documents.Count, contentResult.Content.Documents.Count);
            Assert.AreEqual(response.NavigationGroups.Count, contentResult.Content.NavigationGroups.Count);
            Assert.AreEqual(response.Documents.ElementAt(0).Id, contentResult.Content.Documents.ElementAt(0).Id);
            Assert.AreEqual(response.Documents.ElementAt(0).Title, contentResult.Content.Documents.ElementAt(0).Title);
            Assert.AreEqual(response.Documents.ElementAt(1).Id, contentResult.Content.Documents.ElementAt(1).Id);
            Assert.AreEqual(response.Documents.ElementAt(1).Title, contentResult.Content.Documents.ElementAt(1).Title);
        }

        /// <summary>
        /// Scenario: Test "GetReplayAlert" method with start and rows
        /// Expectation: Result should be sent documents and navigation group with start to endrows.
        /// </summary>
        [TestMethod]
        public void GetReplayAlertUnauthorizedTest()
        {
            //Arrange
            var response = new AuthenticateAlertReplayResponse() {Status = ResponseStatus.NotFound };
            const string viewId = "b49b0b5c-8142-4859-a058-353f5358e2a2";

            _mockAlertService.Setup(x => x.AuthenticateAlertReplay(It.IsAny<string>())).Returns(response);
            
            //Act
            var actual = _target.GetReplayAlert(viewId, AlertReplayRequest);
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(HttpStatusCode.Unauthorized, contentResult.Response.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "GetReplayAlert" method with start and rows
        /// Expectation: Result should be sent documents and navigation group with start to endrows.
        /// </summary>
        [TestMethod]
        public void GetReplayAlertBadRequestTest()
        {
            //Arrange
            const string viewId = "b49b0b5c-8142-4859-a058-353f5358e2a2";
            _mockAlertService.Setup(x => x.AuthenticateAlertReplay(It.IsAny<string>())).Returns<AuthenticateAlertReplayResponse>(null);
            
            //Act
            var actual = _target.GetReplayAlert(viewId, AlertReplayRequest);
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(HttpStatusCode.BadRequest, contentResult.Response.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "GetReplayAlert" method with null request
        /// Expectation: Result should be sent documents and navigation groups to default rows.
        /// </summary>
        [TestMethod]
        public void GetReplayAlertForDossierWithNewDossierSearchPageFeatureOnTest()
        {
            //Arrange
            var response = SearchResponseData;
            const string viewId = "b49b0b5c-8142-4859-a058-353f5358e2a2";
            _mockAlertService.Setup(x => x.ReplayAlert(It.IsAny<string>(), It.IsAny<AlertReplayRequest>())).Returns(response);
            _mockAlertService.Setup(x => x.AuthenticateAlertReplay(It.IsAny<string>())).Returns(AuthReplayResponseForDossier);
            
            //Act
            var actual = _target.GetReplayAlert(viewId, null);
            var contentResult = actual as OkNegotiatedContentResult<Models.Version1.Search.SearchResponse>;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual(response.Count, contentResult.Content.Count);
            Assert.AreEqual(response.Documents.Count, contentResult.Content.Documents.Count);
            Assert.AreEqual(response.NavigationGroups.Count, contentResult.Content.NavigationGroups.Count);
            Assert.AreEqual(response.Documents.ElementAt(0).Id, contentResult.Content.Documents.ElementAt(0).Id);
            Assert.AreEqual(response.Documents.ElementAt(0).Title, contentResult.Content.Documents.ElementAt(0).Title);
            Assert.AreEqual(response.Documents.ElementAt(1).Id, contentResult.Content.Documents.ElementAt(1).Id);
            Assert.AreEqual(response.Documents.ElementAt(1).Title, contentResult.Content.Documents.ElementAt(1).Title);
        }

        #endregion

        #region Test Data       
        /// <summary>
        /// Gets the alert request.
        /// </summary>
        /// <value>
        /// The alert request.
        /// </value>
        private static AlertRequest AlertRequest
        {
            get
            {
                var request = new AlertRequest()
                {
                    Sort = "Name",
                    Start = 1,
                    Rows = 10,
                    Q = "ab"

                };
                return request;
            }
        }

        /// <summary>
        /// Gets the alert views request.
        /// </summary>
        /// <value>
        /// The alert views request.
        /// </value>
        private static AlertViewsRequest AlertViewsRequest
        {
            get
            {
                var request = new AlertViewsRequest()
                {
                    Start = 1,
                    Rows = 10
                };
                return request;
            }
        }
        /// <summary>
        /// Gets the alert response data with search text.
        /// </summary>
        /// <value>
        /// The alert response data with search text.
        /// </value>
        private static AlertResponse AlertResponseDataWithSearchText
        {
            get
            {
                var sourceListResponse = new AlertResponse
                {
                    Count = 2
                };
                sourceListResponse.Alerts.AddRange(AlertItemsWithSearchText);
                return sourceListResponse;
            }
        }

        /// <summary>
        /// Gets the alert items with search text.
        /// </summary>
        /// <value>
        /// The alert items with search text.
        /// </value>
        private static List<AlertData> AlertItemsWithSearchText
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
                                DateCreated = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture),
                                TotalEmailSent = 10,
                                Shared = true,
                                Filters = new List<string>()
                            },
                         new AlertData
                            {
                                Id = 2,
                                Name = "alert-abc",
                                SearchType = "basic search",
                                SearchText = "ab",
                                DateCreated = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture),
                                TotalEmailSent = 50,
                                Shared = false,
                                Filters = new List<string>()
                            },
                    };
            }
        }

        /// <summary>
        /// Gets the alert views response data.
        /// </summary>
        /// <value>
        /// The alert views response data.
        /// </value>
        private static AlertViewsResponse AlertViewsResponseData
        {
            get
            {

                var alertViewsData = new List<AlertViewData>
                {
                    new AlertViewData()
                    {
                        Id = "b49b0b5c-8142-4859-a058-353f5358e2a2",
                        EmailSentOn = DateTimeHelper.GetUniversalTime(DateTime.Now),
                        DocumentCount = 10
                    },
                    new AlertViewData()
                    {
                        Id = "d4eb3cdb-ec1b-44a4-aeb0-9790a4ce05e9",
                        EmailSentOn = DateTimeHelper.GetUniversalTime(DateTime.Now),
                        DocumentCount = 10
                    }
                };
                var response = new AlertViewsResponse()
                {
                    Count = 2,
                    Views = alertViewsData
                };

                return response;
            }
        }

        /// <summary>
        /// Gets the search response data.
        /// </summary>
        /// <value>
        /// The search response data.
        /// </value>
        private static Models.Version1.Search.SearchResponse SearchResponseData
        {
            get
            {
                var response =  new Models.Version1.Search.SearchResponse
                {
                    Count = 2,
                    Documents = new List<Document>(),
                    NavigationGroups = new List<NavigationGroup>()
                };
                response.Documents.Add(new Document
                {
                    Id = "17321931",
                    Title = "Nederlands Juristenblad, Fiscaal recht",
                    Subtitle = "NJB 2016/572 - 15-03-2016",
                    Url = "https://localhost/LIWeb/documents/17321931?srcfrm=basic+search&stext=recht&docindex=1"
                }); response.Documents.Add(new Document
                {
                    Id = "17321932",
                    Title = "Nederlands Juristenblad, Fiscaal recht2",
                    Subtitle = "NJB 2016/573 - 16-03-2016",
                    Url = "https://localhost/LIWeb/documents/17321932?srcfrm=basic+search&stext=recht2&docindex=1"
                });
                return response;
            } 
        }
        
        /// <summary>
        /// Gets the alert replay request.
        /// </summary>
        /// <value>
        /// The alert replay request.
        /// </value>
        private static AlertReplayRequest AlertReplayRequest
        {
            get
            {
                var request = new AlertReplayRequest()
                {
                    Start = 1,
                    Rows = 10,
                };
                return request;
            }
        }

        private static AuthenticateAlertReplayResponse AuthReplayResponse
        {
            get
            {
               return new AuthenticateAlertReplayResponse()
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.Basic
               };
            }
        }

        /// <summary>
        /// Gets the authentication replay response for dossier.
        /// </summary>
        /// <value>
        /// The authentication replay response for dossier.
        /// </value>
        private static AuthenticateAlertReplayResponse AuthReplayResponseForDossier
        {
            get
            {
                return new AuthenticateAlertReplayResponse()
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.Dossier
                };
            }
        }

        #endregion
    }
}
