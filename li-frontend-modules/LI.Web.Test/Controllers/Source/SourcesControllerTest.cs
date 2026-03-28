using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Core.Text;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Awareness.SourceSearch;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.SearchV2;
using LI.Model.BusinessModel.Source;
using LI.Web.Controllers.Source;
using LI.Web.Core.Configuration;
using LI.Web.Core.Features;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AutoCompleteSuggestion = LI.Model.BusinessModel.Search.AutoCompleteSuggestion;
using NavigationGroup = LI.Model.BusinessModel.Search.Navigation.NavigationGroup;
using SourcePreviewRequest = LI.Web.Model.SourcePreviewRequest;
using SourceRequest = LI.Web.Model.SourceRequest;

namespace LI.Web.Test.Controllers.Source
{
    /// <summary>
    /// Test Class for Sources Controller 
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class SourcesControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private SourcesController _target;

        /// <summary>
        /// The mock feature kiosk
        /// </summary>
        private IFeature _mockFeatureKiosk;

        /// <summary>
        /// The mock site tour feature
        /// </summary>
        private IFeature _mockWebSiteTourFeature;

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
            _mockFeatureKiosk = MockRepository.GenerateMock<IFeature>();
            _mockWebSiteTourFeature = MockRepository.GenerateMock<IFeature>();
            _target = new SourcesController
            {
                SourceService = MockSearchSourceServiceProxy,
                AlertService = MockAlertServiceProxy,
                UserPreferencesServiceProxy = MockUserPreferencesServiceProxy,
                HomepageSourceService = MockHomepageSourceServiceProxy,
                WebsiteTourService = MockWebsiteTourServiceProxy,
                LogManager = MockLoggingManager,
                HomepageLibraryCatalogService = MockHomepageLibraryCatalogServiceProxy,
                ResultService = MockResultServiceProxy,
                LoggingService = MockLoggingServiceProxy
            };
            CommonFunction.NpsFeedbackCampaignManager = MockNpsFeedbackCampaignManager;
            InitializeController(_target);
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

        #region Method

        /// <summary>
        /// Scenario: Test Index action with search text and sorting preference in query string
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange 
            var request = new SourceRequest
            {
                SearchText = "Asser Serie",
                SortBy = "CURRENTCONTENT"
            };
            SessionManager.SourcePageSortingPreference = "NAME";

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SourceRequestViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(request.SearchText, viewModel.SearchText);
            Assert.AreEqual(request.SortBy, viewModel.SortBy);
        }

        /// <summary>
        /// Scenario: Test Index action in edit alert mode
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexInEditAlertModeTest()
        {
            //Arrange 
            var request = new SourceRequest
            {
                AlertId = 2,
                SortBy = "RELEVANCE_DESC"
            };
            SessionManager.SourcePageSortingPreference = "NAME";
            var expectedResponse = SourcesByAlertResponse;
            var alertDetails = new AlertDetails
            {
                Name = "Test",
                Note = "This is test",
                SearchText = "recht",
                SortBy = "RELEVANCE_DESC",
                SearchType = "basic search"
            };
            MockAlertServiceProxy.Expect(x => x.GetDetails(1, 2)).Return(alertDetails).IgnoreArguments();
            MockAlertServiceProxy.Expect(x => x.GetSourcesByAlert(null)).Return(expectedResponse).IgnoreArguments();
            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SourceRequestViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.IsNotNull(viewModel.ContainerSources, "ContainerSources should  not be null");
            Assert.AreEqual(expectedResponse.Sources.Count, viewModel.ContainerSources.Count, "Invalid ContainerSources count");
        }

        /// <summary>
        /// Scenario: Test Index action in edit alert mode when user has no access to passed alert id
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void IndexInEditAlertModeWithNoAccessTest()
        {
            //Arrange 
            var request = new SourceRequest
            {
                AlertId = 2
            };
            SessionManager.SourcePageSortingPreference = "NAME";
            var expectedResponse = SourcesByAlertResponseWithNoAccess;
            var alertDetails = new AlertDetails
            {
                Name = "Test",
                Note = "This is test",
                SearchText = "recht",
                SortBy = "RELEVANCE_DESC",
                SearchType = "basic search"
            };
            MockAlertServiceProxy.Expect(x => x.GetDetails(1, 2)).Return(alertDetails).IgnoreArguments();
            MockAlertServiceProxy.Expect(x => x.GetSourcesByAlert(null)).Return(expectedResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index action when Sources tour is auto-triggered.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithAutoTriggerSourcesTourTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                SearchText = "Asser Serie",
                SortBy = "CURRENTCONTENT"
            };
            SessionManager.SourcePageSortingPreference = "NAME";
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Sources)).Return(true).IgnoreArguments();
            _mockWebSiteTourFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = 1;
            const bool expectedAutoLaunchSourcesTour = true;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SourceRequestViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(expectedAutoLaunchSourcesTour, viewModel.AutoLaunchSourcesTour);
        }

        /// <summary>
        /// Scenario: Test Index action when Sources tour is not auto-triggered.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithoutAutoTriggerSourcesTourTest()
        {
            //Arrange  //Arrange
            var request = new SourceRequest
            {
                SearchText = "Asser Serie",
                SortBy = "CURRENTCONTENT"
            };
            SessionManager.SourcePageSortingPreference = "NAME";
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Sources)).Return(false).IgnoreArguments();
            _mockWebSiteTourFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = 1;
            const bool expectedAutoLaunchSourcesTour = false;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SourceRequestViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(expectedAutoLaunchSourcesTour, viewModel.AutoLaunchSourcesTour);
        }

        /// <summary>
        /// Scenario: Test Index action in edit alert mode
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexInEditAlertModeForSourceAndCatalogTest()
        {
            //Arrange 
            var request = new SourceRequest
            {
                AlertId = 2
            };
            SessionManager.SourcePageSortingPreference = "NAME";
            var alertDetails = new AlertDetails
            {
                Name = "Test",
                Note = "This is test",
                SearchText = "recht",
                SortBy = "RELEVANCE_DESC",
                SearchType = "SOURCE_AND_CATALOG"
            };
            MockAlertServiceProxy.Expect(x => x.GetDetails(1, 2)).Return(alertDetails).IgnoreArguments();
            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SourceRequestViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
        }


        /// <summary>
        /// Scenario: User clicks on one of source preview icon which have source type and law areas values in source 
        /// Expectation: Actual values should return source type, title formatted value,IsbnIssn,permalinkUrl and law area count should be same as test data.
        /// </summary>
        [TestMethod]
        public void GetSourcePreviewWithLawAreasAndSourceTypeValuesTest()
        {
            // Arrange
            var response = SourcePreviewResponseObject;
            _mockFeatureKiosk.Expect(x => x.IsEnable()).Return(true);
            MockSearchSourceServiceProxy.Expect(x => x.GetPreview(null)).Return(response).IgnoreArguments();
            const string selectedDisplayCode = "AB";
            var permalinkUrl = WebsiteUrlManager.WebsiteBaseAddress + "PermaLink?sourceId=source-134";
            var publicationTitle = StringHelper.CheckMaxLengthAndApplyFormatText(response.Title, ConfigurationParameter.SourcePreviewTitleMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
            var request = new SourcePreviewRequest { DisplayCode = selectedDisplayCode, SourceIndex = 1, SearchText = "recht" };
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.GetSourcePreview(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(publicationTitle.Item1, actual.GetObject<string>("Title"));
            Assert.AreEqual(response.LawAreas.Count, actual.GetObject<List<string>>("LawAreas").Count);
            Assert.AreEqual("Tijdschriften > AB", actual.GetObject<string>("HierarchyBreadcrumb"));
            Assert.AreEqual(permalinkUrl, actual.GetObject<string>("PermalinkUrl"));
            Assert.AreEqual("9789013122008", actual.GetObject<string>("IsbnIssn"));
        }

        /// <summary>
        /// Scenario: User clicks on one of source preview icon which have publication start and end dates 
        /// Expectation: Actual values should return total availability along with other fields
        /// </summary>
        [TestMethod]
        public void GetSourcePreviewWithPublicationStartAndEndDateTest()
        {
            // Arrange
            var response = SourcePreviewResponseObjectWithPublicationStartAndEndDates;
            _mockFeatureKiosk.Expect(x => x.IsEnable()).Return(true);
            MockSearchSourceServiceProxy.Expect(x => x.GetPreview(null)).Return(response).IgnoreArguments();
            const string selectedDisplayCode = "DAR";
            const string totalAvailability = "Toegang vanaf 2011 t/m 2012";
            var request = new SourcePreviewRequest { DisplayCode = selectedDisplayCode, SourceIndex = 1, ResultDocumentType = ResultDocumentType.Catalog, SearchText = "recht" };
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.GetSourcePreview(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(totalAvailability, actual.GetObject<string>("TotalAvailability"));
        }


        /// <summary>
        /// Scenario: User clicks on one of source preview icon which have issue number value in source 
        /// Expectation: Actual values should return title formatted value and recent edition value.
        /// </summary>
        [TestMethod]
        public void GetSourcePreviewWithIssueNumberValueTest()
        {
            // Arrange
            var response = SourcePreviewResponseDataWithIssueNumber;
            _mockFeatureKiosk.Expect(x => x.IsEnable()).Return(true);
            MockSearchSourceServiceProxy.Expect(x => x.GetPreview(null)).Return(response).IgnoreArguments();
            const string selectedDisplayCode = "Aanbestedingsbesluit";
            var publicationTitle = StringHelper.CheckMaxLengthAndApplyFormatText(response.Title, ConfigurationParameter.SourcePreviewTitleMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
            var issueNumber = response.FormattedIssueNumber;
            var lastAdditionDate = response.FormattedPublicationDate;
            var request = new SourcePreviewRequest { DisplayCode = selectedDisplayCode, SourceIndex = 1 };

            //Act
            var actual = _target.GetSourcePreview(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(publicationTitle.Item1, actual.GetObject<string>("Title"));
            Assert.AreEqual(issueNumber, actual.GetObject<string>("IssueNumber"));
            Assert.AreEqual(lastAdditionDate, actual.GetObject<string>("LastAdditionDate"));
        }

        /// <summary>
        /// Scenario: User enters invalid source id 
        /// Expectation: Actual values should return success, selfRedirect and pageRefresh value as false.
        /// </summary>
        [TestMethod]
        public void GetSourcePreviewTest()
        {
            // Arrange
            MockSearchSourceServiceProxy.Expect(x => x.GetPreview(null)).Return(null).IgnoreArguments();
            const string selectedDisplayCode = "Aanbestedingsbesluit";
            var request = new SourcePreviewRequest { DisplayCode = selectedDisplayCode, SourceIndex = 1 };

            //Act
            var actual = _target.GetSourcePreview(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User clicks on one of source preview icon which is group result which further expand at source overview page. 
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void GetSourcePreviewOfGroupSourceTest()
        {
            // Arrange
            var response = SourcePreviewResponseOfGroupSource;
            _mockFeatureKiosk.Expect(x => x.IsEnable()).Return(true);
            var expectedPermalinkUrl = WebsiteUrlManager.WebsiteBaseAddress + "PermaLink?sourceId=source-134";
            MockSearchSourceServiceProxy.Expect(x => x.GetPreview(null)).Return(response).IgnoreArguments();
            var request = new SourcePreviewRequest { DisplayCode = "1|600_Commentaar|250_Lexplicatie", SourceIndex = 5, DocumentId = "102777" };

            //Act
            var actual = _target.GetSourcePreview(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("Kluwer", actual.GetObject<string>("Publisher"));
            Assert.AreEqual(expectedPermalinkUrl, actual.GetObject<string>("PermalinkUrl"));
        }

        /// <summary>
        /// Scenario: User clicks on one of source preview icon which is library catalog source. 
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void GetSourcePreviewOfLibraryCatalogTypeSourceTest()
        {
            // Arrange
            var response = SourcePreviewResponseOfLibraryCatalog;
            _mockFeatureKiosk.Expect(x => x.IsEnable()).Return(true);
            MockSearchSourceServiceProxy.Expect(x => x.GetPreview(null)).Return(response).IgnoreArguments();
            var publicationTitle = StringHelper.CheckMaxLengthAndApplyFormatText(response.Title, ConfigurationParameter.SourcePreviewTitleMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
            var request = new SourcePreviewRequest { SourceIndex = 1, DocumentId = "114907" };

            //Act
            var actual = _target.GetSourcePreview(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(publicationTitle.Item1, actual.GetObject<string>("Title"));
            Assert.AreEqual(response.LawAreas.Count, actual.GetObject<List<string>>("LawAreas").Count);
            Assert.AreEqual("Intern > LI Catalogus", actual.GetObject<string>("HierarchyBreadcrumb"));
            Assert.AreEqual("9789047002390", actual.GetObject<string>("IsbnIssn"));
        }

        /// <summary>
        /// Scenario: User selects source item and perform search on selected values 
        /// Expectation: Actual values should return success, selfRedirect, pageRefresh value as true and response value should not be null and must be new search page url.
        /// </summary>
        [TestMethod]
        public void PerformSearchOnSourceItemsTest()
        {
            //Act
            var actual = _target.PerformSearchOnSourceItems(TestData.SourceListForPerformSearch) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.IsNotNull(actual.GetObject<string>("response"));
            Assert.AreEqual(@"/search?st=ss&source=Recht.nl&source=ABkort+(PDF)&source=Achtergestelde+vorderingen", actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User does not selected any sources and perform search 
        /// Expectation: Actual values should return success, selfRedirect and pageRefresh value as false.
        /// </summary>
        [TestMethod]
        public void PerformSearchOnSourceItemsWithSuccessStatusAsFailTest()
        {
            //Act
            var actual = _target.PerformSearchOnSourceItems(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When User click on sources list page
        /// Expectation: Actual values should return success as status, and source list response model should not be null. SourceList response model should have same number of count for navigation and sources with compare to test data.
        /// </summary>
        [TestMethod]
        public void SearchSourcesTest()
        {
            // Arrange
            var response = SourceListResponseData;
            MockSearchSourceServiceProxy.Expect(x => x.PerformSearch(null)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.SearchSource(SourceRequestViewModel);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var sourceListResponseModel = actual.GetObject<SourceListResponse>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(response.Sources.Count, sourceListResponseModel.Count);
            Assert.AreEqual(response.Navigation.Count, sourceListResponseModel.Navigation.Count);
        }

        /// <summary>
        /// Scenario: When User changes sorting on sources list page 
        /// Expectation: Actual values should return success as status, and source list should be sorted as per sort value, sorting session should be updated 
        /// </summary>
        [TestMethod]
        public void SearchSourcesWithSortingSearchActionTest()
        {
            // Arrange
            var response = SourceListResponseData;
            MockSearchSourceServiceProxy.Expect(x => x.PerformSearch(null)).Return(response).IgnoreArguments();
            MockUserPreferencesServiceProxy.Expect(x => x.SaveSourcePageSortingPreference(null)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.SourcePageSortingPreference = "NAME";

            //Act
            var actual = _target.SearchSource(SourceRequestViewModelWithSorting);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var sourceListResponseModel = actual.GetObject<SourceListResponse>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(response.Sources.Count, sourceListResponseModel.Count);
            Assert.AreEqual(response.Navigation.Count, sourceListResponseModel.Navigation.Count);
            Assert.AreEqual(SourceRequestViewModelWithSorting.SortBy, SessionManager.SourcePageSortingPreference, "Invalid SourcePageSortingPreference session value");
        }

        /// <summary>
        /// Scenario: When User changes sorting on sources list page 
        /// Expectation: Actual values should return success as status, and source list should be sorted as per sort value, sorting session should not be updated 
        /// </summary>
        [TestMethod]
        public void SearchSourcesWithSortingSearchActionAndEmptySortValueTest()
        {
            // Arrange
            var response = SourceListResponseData;
            MockSearchSourceServiceProxy.Expect(x => x.PerformSearch(null)).Return(response).IgnoreArguments();
            MockUserPreferencesServiceProxy.Expect(x => x.SaveSourcePageSortingPreference(null)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const string sortBy = "NAME";
            SessionManager.SourcePageSortingPreference = sortBy;

            //Act
            var actual = _target.SearchSource(SourceRequestViewModelWithSortingActionAndEmptySortingValue);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var sourceListResponseModel = actual.GetObject<SourceListResponse>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(response.Sources.Count, sourceListResponseModel.Count);
            Assert.AreEqual(response.Navigation.Count, sourceListResponseModel.Navigation.Count);
            Assert.AreEqual(sortBy, SessionManager.SourcePageSortingPreference, "Invalid SourcePageSortingPreference session value");
        }

        /// <summary>
        /// Scenario: User search with unavailable source
        /// Expectation: Actual values should return success as false.
        /// </summary>
        [TestMethod]
        public void SearchSourcesWithNoSourceFoundTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.SearchSource(SourceRequestViewModel);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User clicks on copy links from source preview
        /// Expectation: Actual values should return document info and title, url should be null.
        /// </summary>
        [TestMethod]
        public void SourceCopyDocumentInfoTest()
        {
            // Arrange
            const string documentInfo = "https://localhost/LIWeb/PermaLink?sourceId=9510905";
            const string documentReference = "Barkhuysen, T.; Marseille, A.T.; Peters, J.A.F.; Schlössels, R.J.N.; Ouden den, W., 25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019, Wolters Kluwer, 2019.";

            //Act
            var actual = _target.SourceCopyDocumentInfo(documentInfo, documentReference) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as CopyDocumentInfoViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(documentInfo, viewModel.DocumentInfo);
            Assert.AreEqual(documentReference, viewModel.Reference);
            Assert.IsNull(viewModel.Title);
            Assert.IsNull(viewModel.Url);
        }

        /// <summary>
        /// Scenario: Request to open selection container lightbox
        /// Expectation: Actual values should return set alertid  
        /// </summary>
        [TestMethod]
        public void LoadSelectionContainerTest()
        {
            // Arrange
            const int alertId = 1;

            //Act
            var actual = _target.LoadSelectionContainer(alertId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SelectionContainerViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(alertId, viewModel.AlertId);
        }

        /// <summary>
        /// Scenario: When user open the list of source and the number of visited sources need to display
        /// Expectation: Result should not be null and returns false
        /// </summary>
        [TestMethod]
        public void GetVisitedSourceByUserFailedTest()
        {
            //Act
            var actual = _target.GetVisitedSourceByUser(null);

            //Assert
            Assert.IsNotNull(actual);
            var response = (List<VisitedSourceResponse>)actual.Data;
            Assert.AreEqual(0, response.Count);
        }

        /// <summary>
        /// Scenario: When user open the list of source and the number of visited sources need to display
        /// Expectation: Result should not be null and returns the list of source last visited
        /// </summary>
        [TestMethod]
        public void GetVisitedSourceByUserTest()
        {
            //Arrange
            const int userId = 115475;
            var sources = new List<string> { "GST", "ELR", "EHRC", "NJ" };
            var visitedSourceRequest = new VisitedSourceRequest { UserId = userId };
            visitedSourceRequest.Sources.AddRange(sources);
            var visitedSourceResponse = new List<VisitedSourceResponse>
            {
                new VisitedSourceResponse {Source = "GST", IsNewDocumentAdded = true},
                new VisitedSourceResponse {Source = "ELR", IsNewDocumentAdded = false},
                new VisitedSourceResponse {Source = "NJ", IsNewDocumentAdded = false}
            };
            MockSearchSourceServiceProxy.Expect(x => x.GetVisitedSourceByUser(visitedSourceRequest)).Return(visitedSourceResponse).IgnoreArguments();

            //Act
            var actual = _target.GetVisitedSourceByUser(sources);

            //Assert
            Assert.IsNotNull(actual);
            var response = (List<VisitedSourceResponse>)actual.Data;
            Assert.AreEqual("GST", response.Where(x => x.Source.Equals("GST")).Select(x => x.Source).FirstOrDefault());
            Assert.AreEqual(true, response.Where(x => x.Source.Equals("GST")).Select(x => x.IsNewDocumentAdded).FirstOrDefault());
            Assert.AreEqual("ELR", response.Where(x => x.Source.Equals("ELR")).Select(x => x.Source).FirstOrDefault());
            Assert.AreEqual(false, response.Where(x => x.Source.Equals("ELR")).Select(x => x.IsNewDocumentAdded).FirstOrDefault());
        }

        /// <summary>
        /// Scenario: When user add source on home page from source list page 
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadAddSourcesOnHomepageTest()
        {
            // Arrange
            var response = AddSourceOnHomepageResponse;
            SessionManager.UserId = TestUserData.UserId;
            MockHomepageSourceServiceProxy.Expect(x => x.CheckSourcesAddOnHomepage(null)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.LoadAddSourcesOnHomepage(SelectedSourceIds.ToArray()) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSelectedSourceOnHomepageViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(response.IsAddSourceOnHomepages.Count, viewModel.AlreadyAddedSourceItems.Count + viewModel.NewSourceItems.Count, "Invalid AllReadyAddedSourceItems Count");
            Assert.AreEqual(3, viewModel.NewSourceItems.Values.Count, "Invalid NewSourceItems.Values Count");
            Assert.AreEqual(2, viewModel.AlreadyAddedSourceItems.Values.Count, "Invalid AllReadyAddedSourceItems.Values Count");
        }

        /// <summary>
        /// Scenario: When user no source add on home page from source list page 
        /// Expectation:  Method should return null view model
        /// </summary>
        [TestMethod]
        public void LoadNullSelectedSourcesOnHomepageTest()
        {
            //Act
            var actual = _target.LoadAddSourcesOnHomepage(null) as HttpStatusCodeResult;

            //Arrange
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user no source add on home page from selected source list page 
        /// Expectation:  Method should return null view model
        /// </summary>
        [TestMethod]
        public void LoadSelectedNullSourcesOnHomepageTest()
        {
            //Act
            var actual = _target.LoadAddSourcesOnHomepage(SelectedSourceIds.ToArray()) as HttpStatusCodeResult;

            //Arrange
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }


        /// <summary>
        /// Scenario: When user add source on home page from source list page is unauthorized for that user
        /// Expectation: Method should return bad request
        /// </summary>
        [TestMethod]
        public void LoadNullSelectedSourcesOnHomepageNoAccessTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockHomepageSourceServiceProxy.Expect(x => x.CheckSourcesAddOnHomepage(null)).Return(AddSourceOnHomepageResponseNoAccess).IgnoreArguments();

            //Act
            var actual = _target.LoadAddSourcesOnHomepage(SelectedSourceIds.ToArray()) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user add multiple sources on home page from source list page 
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void AddSelectedSourcesOnHomepageTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockHomepageSourceServiceProxy.Expect(x => x.SaveSourceOnHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.AddSelectedSourcesOnHomepage(SelectedSourceIds.ToArray()) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: When user add no sources on home page from source list page 
        /// Expectation:  Method should return status as false
        /// </summary>
        [TestMethod]
        public void AddNullSelectedSourcesOnHomepageTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockHomepageSourceServiceProxy.Expect(x => x.SaveSourceOnHomepage(null)).Return(ResponseStatus.InvalidSourceId).IgnoreArguments();

            //Act
            var actual = _target.AddSelectedSourcesOnHomepage(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"), "Invalid status");
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"), "Invalid status");
        }

        /// <summary>
        /// Scenario: When user trying an invalid source 
        /// Expectation: Method should return status as false with message
        /// </summary>
        [TestMethod]
        public void AddInvalidSourcesOnHomepageTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockHomepageSourceServiceProxy.Expect(x => x.SaveSourceOnHomepage(null)).Return(ResponseStatus.InvalidSourceId).IgnoreArguments();

            //Act
            var actual = _target.AddSelectedSourcesOnHomepage(SelectedSourceIds.ToArray()) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
            var viewModel = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.InvalidSource, viewModel.Message);
        }

        /// <summary>
        /// Scenario: When user add multiple sources on home page from source list page added source unauthorized
        /// Expectation: Method should return bad request
        /// </summary>
        [TestMethod]
        public void AddSelectedSourcesOnHomepageForNoAccessTest()
        {
            //Act
            var actual = _target.AddSelectedSourcesOnHomepage(SelectedSourceIds.ToArray()) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test the action/method when User pass invalid object as null which does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetSourceOptionWithBadRequestStatusTest()
        {
            //Act
            var actual = _target.GetSourceOption(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test the action/method when user pass valid object for get data 
        /// Expectation: Result should not be null and returns should be SourceOptionResponse as success with list of documents
        /// </summary>
        [TestMethod]
        public void GetSourceOptionTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockSearchSourceServiceProxy.Expect(x => x.GetSourceOption(null)).Return(SourceOptionResponse).IgnoreArguments();
            const int expectedCount = 1;

            //Act
            var actual = _target.GetSourceOption(SourceOptionRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            var sourceOptionResponse = actual.GetObject<SourceOptionResponse>("SourcePreview");
            Assert.IsNotNull(sourceOptionResponse);
            Assert.AreNotEqual(0, sourceOptionResponse.SourceOptionResponseMetadata.Count, "Data must be greater than 0");
            Assert.AreEqual(expectedCount, sourceOptionResponse.SourceOptionResponseMetadata.Count);
            var response = sourceOptionResponse.SourceOptionResponseMetadata.First();
            Assert.AreEqual("Compendium erfrecht", response.DisplayCode);
            Assert.AreEqual("20356730", response.DocumentId);
            Assert.AreEqual(true, response.IsBook);
            Assert.AreEqual(true, response.IsFallbackOn);
            Assert.AreEqual(true, response.ShowAlertLink);
            Assert.AreEqual(2368, response.SourceId);
        }

        /// <summary>
        /// Scenario: Test search source method when exception was raised.
        /// Expectation: Result should not be null and returns the error message.
        /// </summary> 
        [TestMethod]
        public void SearchSourceExceptionTest()
        {
            //Arrange
            MockSearchSourceServiceProxy.Expect(x => x.PerformSearch(null)).Throw(new HttpException("invalid data")).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockLoggingManager.Expect(x => x.LogException(null, null)).IgnoreArguments();

            //Act
            var actual = _target.SearchSource(SourceRequestViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ClientSideApplicationErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test search source method when when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "queryparser"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "lucene"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "ParseException")]
        [TestMethod]
        public void SearchSourceWhenSolrExceptionTest()
        {
            //Arrange
            MockSearchSourceServiceProxy.Expect(x => x.PerformSearch(null)).Throw(new HttpException("org.apache.lucene.queryparser.classic.ParseException")).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockLoggingManager.Expect(x => x.LogException(null, null)).IgnoreArguments();

            //Act
            var actual = _target.SearchSource(SourceRequestViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.SolrSearchParseErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: When user want to delete the selected source from the homepage but passes null as argument.
        /// Expectation: Response should not be null and return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadRemoveSelectedSourceFromHomepageNullTest()
        {
            //Act
            var actual = _target.LoadRemoveSelectedSourceFromHomepage(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to delete the selected source from the homepage and open the lightbox for confirmation.
        /// Expectation: Response should not be null and returns partial view with appropriate view model.
        /// </summary>
        [TestMethod]
        public void LoadRemoveSelectedSourceFromHomepageTest()
        {
            //Arrange
            var removeDossierFromHomepage = new RemoveSourceFromHomepage
            {
                SourceId = 1147,
                Title = "JDC"
            };

            //Act
            var actual = _target.LoadRemoveSelectedSourceFromHomepage(removeDossierFromHomepage) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as RemoveSourceFromHomepageViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(viewModel.SourceId, removeDossierFromHomepage.SourceId);
            Assert.AreEqual(viewModel.Title, removeDossierFromHomepage.Title);
        }

        /// <summary>
        /// Scenario: When user want to delete the selected source from the homepage but invalid data as argument.
        /// Expectation: Response should not be null and return bad request status code.
        /// </summary>
        [TestMethod]
        public void RemoveSelectedSourceFromHomepageNullTest()
        {
            //Act
            var actual = _target.RemoveSelectedSourceFromHomepage(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to delete the selected source from the homepage and it is successfully deleted.
        /// Expectation: Response should not be null and return true as success result.
        /// </summary>
        [TestMethod]
        public void RemoveSelectedSourceFromHomepageTest()
        {
            //Arrange
            var removeSourceFromHomepageViewModel = new RemoveSourceFromHomepageViewModel
            {
                SourceId = 1147
            };
            MockHomepageSourceServiceProxy.Expect(x => x.RemoveSelectedSourceFromHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.RemoveSelectedSourceFromHomepage(removeSourceFromHomepageViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }


        /// <summary>
        /// Scenario: When user want to delete the selected source from the homepage and it is not deleted.
        /// Expectation: Response should not be null and return true as success result.
        /// </summary>
        [TestMethod]
        public void RemoveSelectedSourceFromHomepageWhenNotDeletedTest()
        {
            //Arrange
            var removeSourceFromHomepageViewModel = new RemoveSourceFromHomepageViewModel
            {
                SourceId = 1147
            };
            MockHomepageSourceServiceProxy.Expect(x => x.RemoveSelectedSourceFromHomepage(null)).Return(ResponseStatus.NotFound).IgnoreArguments();

            //Act
            var actual = _target.RemoveSelectedSourceFromHomepage(removeSourceFromHomepageViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user clicked on the alphabetical filter "A".
        /// Expectation: Result should not be null and returns all the sources with primary title start with A.
        /// </summary>
        [TestMethod]
        public void SearchSourcesWithAlphabeticalFilterTest()
        {
            // Arrange
            var response = SourceListResponseData;
            MockSearchSourceServiceProxy.Expect(x => x.PerformSearch(null)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            var sourceRequestViewModel = SourceRequestViewModel;
            sourceRequestViewModel.AlphabeticalFilters.AddRange(new List<string> { "A" });

            //Act
            var actual = _target.SearchSource(sourceRequestViewModel);

            //Assert
            Assert.IsNotNull(actual);
            var sourceListResponseModel = actual.GetObject<SourceListResponse>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(response.Sources.Count, sourceListResponseModel.Count);
            Assert.AreEqual(response.Navigation.Count, sourceListResponseModel.Navigation.Count);
        }

        /// <summary>
        /// Scenario: When user want to delete the selected catalog from the homepage but passes null as argument.
        /// Expectation: Response should not be null and return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadRemoveSelectedCatalogFromHomepageNullTest()
        {
            //Act
            var actual = _target.LoadRemoveSelectedCatalogFromHomepage(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to delete the selected catalog
        /// Expectation: Response should not be null and returns partial view with appropriate view model.
        /// </summary>
        [TestMethod]
        public void LoadRemoveSelectedCatalogFromHomepageTest()
        {
            //Arrange
            var removeCatalogFromHomepage = new RemoveCatalogFromHomepage()
            {
                DocumentId = "1147",
                Title = "Catalog"
            };

            //Act
            var actual = _target.LoadRemoveSelectedCatalogFromHomepage(removeCatalogFromHomepage) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as RemoveCatalogFromHomepageViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(viewModel.DocumentId, removeCatalogFromHomepage.DocumentId);
            Assert.AreEqual(viewModel.Title, removeCatalogFromHomepage.Title);
        }

        /// <summary>
        /// Scenario: When the user  add catalog on homepage.
        /// Expectation: Response should not be null and returns partial view with appropriate view model.
        /// </summary>
        [TestMethod]
        public void LoadAddCatalogOnHomepageTest()
        {
            // Arrange
            const string documentId = "456123";
            var response = AddCatalogOnHomepageResponse;
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.CheckCatalogAddOnHomepage(null)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.LoadAddCatalogOnHomepage(documentId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSelectedCatalogOnHomepageViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(1, viewModel.NewCatalogItems.Values.Count);
        }

        /// <summary>
        /// Scenario: When the user add catalog on homepage and than max limit is reached .
        /// Expectation: Response should not be null and returns partial view with appropriate view model.
        /// </summary>
        [TestMethod]
        public void LoadAddCatalogOnHomepageForMaxLimitReachedTest()
        {
            // Arrange
            const string documentId = "456123";
            var addCatalogOnHomepageResponse = new AddCatalogOnHomepageResponse
            {
                IsCatalogAddedOnHomepages = new IsItemAddOnHomepageResponse
                {
                    Id = 753,
                    Name = "Test New Catalog"
                },
                Status = ResponseStatus.MaxLimitReached
            };
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.CheckCatalogAddOnHomepage(null)).Return(addCatalogOnHomepageResponse).IgnoreArguments();

            //Act
            var actual = _target.LoadAddCatalogOnHomepage(documentId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSelectedCatalogOnHomepageViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(ResponseStatus.MaxLimitReached, viewModel.Status);
        }

        /// <summary>
        /// Scenario: When user no catalog add on home page from catalog list page 
        /// Expectation:  Method should return null view model
        /// </summary>
        [TestMethod]
        public void LoadNullSelectedCatalogsOnHomepageTest()
        {
            //Act
            var actual = _target.LoadAddCatalogOnHomepage(null) as HttpStatusCodeResult;

            //Arrange
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user add catalog on home page from catalog list page is unauthorized for that user
        /// Expectation: Method should return bad request
        /// </summary>
        [TestMethod]
        public void LoadNullSelectedCatalogOnHomepageNoAccessTest()
        {
            // Arrange
            const string documentId = "435671";
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.CheckCatalogAddOnHomepage(null)).Return(AddCatalogOnHomepageResponseNoAccess).IgnoreArguments();

            //Act
            var actual = _target.LoadAddCatalogOnHomepage(documentId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user adds catalog on home page from source list page 
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void AddSelectedCatalogOnHomepageTest()
        {
            // Arrange
            const string documentId = "435679";
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.SaveCatalogOnHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.AddSelectedCatalogOnHomepage(documentId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: When user add catalog on home page from source list page for null request 
        /// Expectation:  Method should return status as false
        /// </summary>
        [TestMethod]
        public void AddSelectedCatalogOnHomepageForNullRequestTest()
        {
            //Act
            var actual = _target.AddSelectedCatalogOnHomepage(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: When user add catalog on home page from source list page added for unauthorized.
        /// Expectation: Method should return bad request
        /// </summary>
        [TestMethod]
        public void AddSelectedCatalogOnHomepageForNoAccessTest()
        {
            // Arrange
            const string documentId = "435679";
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.SaveCatalogOnHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.AddSelectedCatalogOnHomepage(documentId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user want to delete the selected catalog from the homepage but invalid data as argument.
        /// Expectation: Response should not be null and return bad request status code.
        /// </summary>
        [TestMethod]
        public void RemoveSelectedCatalogFromHomepageNullTest()
        {
            //Act
            var actual = _target.RemoveSelectedCatalogFromHomepage(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to delete the selected catalog from the homepage.
        /// Expectation: Response should not be null 
        /// </summary>
        [TestMethod]
        public void RemoveSelectedCatalogFromHomepageTest()
        {
            //Arrange
            var removeCatalogFromHomepageViewModel = new RemoveCatalogFromHomepageViewModel
            {
                DocumentId = "413567"
            };
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.RemoveSelectedCatalogFromHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.RemoveSelectedCatalogFromHomepage(removeCatalogFromHomepageViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: When user want to delete the selected catalog from the homepage.
        /// Expectation: Response should not be null 
        /// </summary>
        [TestMethod]
        public void RemoveSelectedCatalogFromHomepageWhenNotDeletedTest()
        {
            //Arrange
            var removeCatalogFromHomepageViewModel = new RemoveCatalogFromHomepageViewModel
            {
                DocumentId = "413567"
            };
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.RemoveSelectedCatalogFromHomepage(null)).Return(ResponseStatus.NotFound).IgnoreArguments();

            //Act
            var actual = _target.RemoveSelectedCatalogFromHomepage(removeCatalogFromHomepageViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User enter search term in sources page secondary search text box.
        /// Expectation: related source items will display. 
        /// </summary>
        [TestMethod]
        public void SourceAutoCompleteSuggestionsTest()
        {
            //Arrange
            const string query = "br";
            var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
            {
                SearchText = query,
                UserId = TestUserData.UserId,
                CompanyId = TestUserData.CompanyId,
                IsSourceRequest = true
            };
            MockResultServiceProxy.Expect(x => x.GetTextSearchAutoCompleteSuggestions(autoCompleteSuggestionRequest)).Return(SourceAutoCompleteSuggestions).IgnoreArguments();

            //Act
            var actual = _target.SourceAutoCompleteSuggestions(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as TextSearchAutoCompleteResults;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Suggestions);
            var suggestions = model.Suggestions as List<TextSearchAutoCompleteGroup>;
            Assert.IsNotNull(suggestions);
            Assert.AreEqual(2, suggestions.Count);
            Assert.AreEqual(AutoCompleteCategory.SourceTitle, suggestions[0].Name);
            Assert.AreEqual("Bron", suggestions[0].Label);
            Assert.IsNotNull(suggestions[0].AutoCompleteSuggestions);
            Assert.AreEqual("AUTOCOMPLETE_SOURCE_000003156", suggestions[0].AutoCompleteSuggestions.ElementAt(0).Id);
            Assert.AreEqual("Brand & Brandweer", suggestions[0].AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual(AutoCompleteCategory.Series, suggestions[1].Name);
            Assert.AreEqual("Serie", suggestions[1].Label);
            Assert.IsNotNull(suggestions[1].AutoCompleteSuggestions);
            Assert.AreEqual("AUTOCOMPLETE_SERIES_000000045", suggestions[1].AutoCompleteSuggestions.ElementAt(0).Id);
            Assert.AreEqual("Fed Fiscale Brochures", suggestions[1].AutoCompleteSuggestions.ElementAt(0).Suggestion);
        }

        /// <summary>
        /// Scenario: User enter search term in sources page secondary search text box.
        /// Expectation: source result will be null. 
        /// </summary>
        [TestMethod]
        public void SourceAutoCompleteSuggestionsWithNullSearchResultTest()
        {
            //Arrange
            const string query = "xy";
            var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
            {
                SearchText = query,
                UserId = TestUserData.UserId,
                CompanyId = TestUserData.CompanyId,
                IsSourceRequest = true
            };
            MockResultServiceProxy.Expect(x => x.GetTextSearchAutoCompleteSuggestions(autoCompleteSuggestionRequest)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.SourceAutoCompleteSuggestions(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as TextSearchAutoCompleteResults;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Suggestions);
            Assert.AreEqual(0, model.Suggestions.Count);
        }

        /// <summary>
        /// Scenario: When User click on replay alert from alert list page with search type source and catalog.  
        /// Expectation: replay result will be shown on source list page  
        /// </summary>
        [TestMethod]
        public void SearchSourcesWithSourceAndCatalogAlertReplayTest()
        {
            // Arrange
            var response = new SourceAndCatalogAlertReplayResponse
            {
                Count = 500,
                Status = ResponseStatus.Success,
                AlertDetail = new AlertDetail
                {
                    Name = "Source and catalog - Wetten.nl",
                    Note = "Test",
                    SearchType = SearchType.SourceAndCatalog,
                    IsSiteChanged = true,
                    IsAlertCriteriaChanged = true
                }
            };
            response.Sources.AddRange(SourceItems);
            response.Navigation.Add(new NavigationGroup
            {
                DisplayText = "Publisher Group",
                Field = SearchIndex.Publisher,
                NavigationItems = new List<NavigationItem>()
            });
            response.Navigation.ElementAt(0).NavigationItems.Add(new NavigationItem() { Count = 1, DisplayText = "Kluwer", Value = "Kluwer" });
            MockSearchSourceServiceProxy.Expect(x => x.SourceAndCatalogAlertReplay(SourceAndCatalogAlertReplayRequest)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.SearchSource(new SourceRequestViewModel() { ViewId = "2c8e2c2a-7fb6-4a2a-ae35-486534caa867" });

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var replayResponse = actual.GetObject<SourceListResponse>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(500, replayResponse.Count);
            Assert.AreEqual(2, replayResponse.Sources.Count);
            Assert.AreEqual(1, replayResponse.Navigation.Count);
            Assert.AreEqual("Source and catalog - Wetten.nl", response.AlertDetail.Name);
        }

        /// <summary>
        /// Scenario: When User click on replay alert from alert list page with search type source and catalog.  
        /// Expectation: Access to the alert should be denied. 
        /// </summary>
        [TestMethod]
        public void SearchSourcesWithSourceAndCatalogAlertReplayAccessDeniedTest()
        {
            // Arrange
            var response = new SourceAndCatalogAlertReplayResponse
            {
                Count = 0,
                AlertDetail = null,
                Status = ResponseStatus.NoAccess
            };
            MockSearchSourceServiceProxy.Expect(x => x.SourceAndCatalogAlertReplay(SourceAndCatalogAlertReplayRequest)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.SearchSource(new SourceRequestViewModel() { ViewId = "2c8e2c2a-7fb6-4a2a-ae35-486534caa867" });

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual("You don't have sufficient privileges to replay this alert.", response.ValidationMessage);
        }

        /// <summary>
        /// Scenario: When User click on sources list page and select any navigation filter.
        /// Expectation: Actual values should return success as status, and source list response model should not be null. SourceList response model should have same number of count for navigation and sources with compare to test data.
        /// </summary>
        [TestMethod]
        public void SearchSourcesWithNavigationFilterTest()
        {
            // Arrange
            var response = SourceListResponseData;
            MockSearchSourceServiceProxy.Expect(x => x.PerformSearch(null)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.SearchSource(SourceRequestWithNavigationFilter);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var sourceListResponseModel = actual.GetObject<SourceListResponse>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(response.Sources.Count, sourceListResponseModel.Count);
            Assert.AreEqual(response.Navigation.Count, sourceListResponseModel.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test Index action when li admin has triggered nps manually.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                NpsUsageType = "first",
                EnableNpsManually = true,
                IsNpsStored = true
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SourceRequestViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.IsTriggeredManually);
            Assert.IsNotNull(viewModel.NpsUsageType);
            Assert.AreEqual("FIRST", viewModel.NpsUsageType);
            Assert.IsTrue(viewModel.IsNpsStored);
        }

        /// <summary>
        /// Scenario: Test Index action when li admin has triggered nps manually without nps usage type.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyWithoutNpsUsageTypeTest()
        {
            var request = new SourceRequest
            {
                EnableNpsManually = true,
                IsNpsStored = false
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SourceRequestViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.IsTriggeredManually);
            Assert.IsNull(viewModel.NpsUsageType);
            Assert.IsFalse(viewModel.IsNpsStored);
        }

        /// <summary>
        /// Scenario: Test Index action when non li admin has triggered nps manually.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyNonLIAdminTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                NpsUsageType = "first",
                EnableNpsManually = true
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SourceRequestViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsFalse(viewModel.IsTriggeredManually);
            Assert.IsNull(viewModel.NpsUsageType);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the source preview response data.
        /// </summary>
        /// <value>
        /// The source preview response data.
        /// </value>
        private static SourcePreviewResponse SourcePreviewResponseObject
        {
            get
            {
                var sourcePreviewResponse = new SourcePreviewResponse
                {
                    LawAreas = TestData.ShortName,
                    Title = "AB Rechtspraak Bestuursrecht",
                    DisplayCode = "AB",
                    FormattedIssueNumber = "2013/03",
                    PublicationStart = "1936",
                    Id = 91,
                    HierarchyBreadcrumb = new List<string> { "Tijdschriften", "AB" },
                    IsbnIssn = "9789013122008",
                    SourceId = "source-134"
                };
                return sourcePreviewResponse;
            }
        }

        /// <summary>
        /// Gets the source preview response of library catalog.
        /// </summary>
        /// <value>
        /// The source preview response of library catalog.
        /// </value>
        private static SourcePreviewResponse SourcePreviewResponseOfLibraryCatalog
        {
            get
            {
                var sourcePreviewResponse = new SourcePreviewResponse
                {
                    LawAreas = TestData.ShortName,
                    Title = "De ondergang van Fortis - Druk:1 - 2015 - LI Catalogus Legal Intelligence",
                    DisplayCode = "LI Catalogus",
                    Id = 666,
                    HierarchyBreadcrumb = new List<string> { "Intern", "LI Catalogus" },
                    IsbnIssn = "9789047002390",
                    Summary = "In enkele dagen tijd werd een van de grootste banken van België geheel ontmanteld. Hoe heeft het zover kunnen komen? In 'De ondergang van Fortis' onderzoekt Thierry Debels de rol van alle verantwoordelijke partijen.",
                    Publisher = "Business Contact"
                };
                return sourcePreviewResponse;
            }
        }

        /// <summary>
        /// Gets the source preview response of group source.
        /// </summary>
        /// <value>
        /// The source preview response of group source.
        /// </value>
        private static SourcePreviewResponse SourcePreviewResponseOfGroupSource
        {
            get
            {
                var sourcePreviewResponse = new SourcePreviewResponse
                {
                    Publisher = "Kluwer",
                    DisplayCode = "1|600_Commentaar|250_Lexplicatie",
                    SourceId = "source-134"
                };
                return sourcePreviewResponse;
            }
        }

        /// <summary>
        /// Gets the source preview response object with publication start and end dates.
        /// </summary>
        /// <value>
        /// The source preview response object with publication start and end dates.
        /// </value>
        private static SourcePreviewResponse SourcePreviewResponseObjectWithPublicationStartAndEndDates
        {
            get
            {
                var sourcePreviewResponse = new SourcePreviewResponse
                {
                    Title = "Dossier Arbeid & Recht (DAR)",
                    DisplayCode = "DAR",
                    FormattedIssueNumber = "2012/12",
                    PublicationStart = "2011",
                    Id = 91,
                    PublicationEnd = "2012"
                };
                return sourcePreviewResponse;
            }
        }

        /// <summary>
        /// Gets the source preview response data with issue number.
        /// </summary>
        /// <value>
        /// The source preview response data with issue number.
        /// </value>
        private static SourcePreviewResponse SourcePreviewResponseDataWithIssueNumber
        {
            get
            {
                var sourcePreviewResponse = new SourcePreviewResponse
                {
                    Title = "Fiscale Berichten Notariaat (FBN)",
                    FormattedIssueNumber = "2011/03",
                    FormattedPublicationDate = "08-04-2011"
                };
                return sourcePreviewResponse;
            }
        }

        /// <summary>
        /// Gets the source list response data.
        /// </summary>
        /// <value>
        /// The source list response data.
        /// </value>
        private static SourceListResponse SourceListResponseData
        {
            get
            {
                var sourceListResponse = new SourceListResponse
                {
                    Status = ResponseStatus.Success,
                    Count = 2
                };
                sourceListResponse.Navigation.AddRange(SourceNavigationList);
                sourceListResponse.Sources.AddRange(SourceItems);
                return sourceListResponse;
            }
        }

        /// <summary>
        /// Gets the source navigation list.
        /// </summary>
        /// <value>
        /// The source navigation list.
        /// </value>
        private static ICollection<NavigationGroup> SourceNavigationList
        {
            get
            {

                var navigationItemList = new List<NavigationItem>
                {
                    new NavigationItem
                    {
                        Count = 1,
                        DisplayText = "BJu",
                        Value = "BJu"
                    }
                };
                return GetNavigationGroups(navigationItemList, SearchIndex.Publisher);
            }
        }

        /// <summary>
        /// Gets the navigation groups.
        /// </summary>
        /// <param name="navigationItemList">The navigation item list.</param>
        /// <param name="groupName">Name of the group.</param>
        /// <returns>Returns list of navigation group.</returns>
        private static ICollection<NavigationGroup> GetNavigationGroups(List<NavigationItem> navigationItemList, string groupName)
        {
            var navigationList = new List<NavigationGroup>();
            var navigation = new NavigationGroup
            {
                Field = groupName,
                NavigationItems = navigationItemList
            };
            navigationList.Add(navigation);
            return navigationList;
        }

        /// <summary>
        /// Gets the source items.
        /// </summary>
        /// <value>
        /// The source items.
        /// </value>
        private static List<SourceItem> SourceItems
        {
            get
            {
                var items = new List<SourceItem>();
                var item = new SourceItem
                {
                    DisplayCode = "Accountantspraktijk",
                    AllowSearch = true,
                    Title = "Accountantspraktijk",
                    PublisherName = "SDU (NDFR)",
                    FormattedIssueNumber = "2007/08",
                    FormattedPublicationDate = "01-12-2007",
                };
                items.Add(item);
                item = new SourceItem
                {
                    DisplayCode = "AM",
                    AllowSearch = true,
                    Title = "Actualiteiten Mededingingsrecht",
                    PublisherName = "SDU",
                    FormattedIssueNumber = "2007/09",
                    FormattedPublicationDate = "01-11-2007",
                };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Gets the source request view model.
        /// </summary>
        /// <value>
        /// The source request view model.
        /// </value>
        private static SourceRequestViewModel SourceRequestViewModel
        {
            get
            {
                var sourceRequestViewModel = new SourceRequestViewModel
                {
                    NavigationFilters = null,
                    SearchText = string.Empty,
                    SortBy = "Name",
                    StartOffset = 0
                };
                return sourceRequestViewModel;
            }
        }

        /// <summary>
        /// Gets the source request with navigation filter.
        /// </summary>
        /// <value>
        /// The source request with navigation filter.
        /// </value>
        private static SourceRequestViewModel SourceRequestWithNavigationFilter
        {
            get
            {
                var sourceRequestViewModel = new SourceRequestViewModel
                {
                    NavigationFilters = new List<string> { "Publisher:Kluwer", "LawArea:Algemeen", "Source_HF:0|550_Boeken", "SOURCE_COLLECTION:7318" },
                    SearchText = string.Empty,
                    SortBy = "Name",
                    StartOffset = 0
                };
                return sourceRequestViewModel;
            }
        }

        /// <summary>
        /// Gets the source request view model with sorting action.
        /// </summary>
        /// <value>
        /// The source request view model.
        /// </value>
        private static SourceRequestViewModel SourceRequestViewModelWithSorting
        {
            get
            {
                var sourceRequestViewModel = new SourceRequestViewModel
                {
                    NavigationFilters = null,
                    SearchText = string.Empty,
                    SortBy = "CURRENTCONTENT",
                    StartOffset = 0,
                    SearchAction = SearchAction.Sorting
                };
                return sourceRequestViewModel;
            }
        }

        /// <summary>
        /// Gets the source request view model with sorting action and empty sorting value.
        /// </summary>
        /// <value>
        /// The source request view model with sorting action and empty sorting value.
        /// </value>
        private static SourceRequestViewModel SourceRequestViewModelWithSortingActionAndEmptySortingValue
        {
            get
            {
                var sourceRequestViewModel = new SourceRequestViewModel
                {
                    NavigationFilters = null,
                    SearchText = string.Empty,
                    SortBy = string.Empty,
                    StartOffset = 0,
                    SearchAction = SearchAction.Sorting
                };
                return sourceRequestViewModel;
            }
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public static SourcesByAlertResponse SourcesByAlertResponse
        {
            get
            {
                var sources = new List<SourceItem>();
                var sourceItem = new SourceItem
                {
                    AllowSearch = true,
                    DisplayCode = "Artikelsgewijs commentaar omgevingsrecht",
                    Id = 3722,
                    PublisherName = "Reed Business",
                    ShowDocument = true,
                    Title = "Artikelsgewijs commentaar omgevingsrecht",
                    FormattedIssueNumber = null,
                    FormattedPublicationDate = null
                };
                sourceItem.SourceTypes.Add("Naslagwerken");
                sources.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    AllowSearch = true,
                    DisplayCode = "Thematisch commentaar Omgevingsrecht",
                    Id = 3721,
                    PublisherName = "Reed Business",
                    ShowDocument = true,
                    Title = "Thematisch commentaar Omgevingsrecht",
                    FormattedIssueNumber = null,
                    FormattedPublicationDate = null
                };
                sourceItem.SourceTypes.Add("Naslagwerken");
                sources.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    AllowSearch = true,
                    DisplayCode = "50 vragen over privacy",
                    Id = 2329,
                    PublisherName = "Kluwer",
                    ShowDocument = true,
                    Title = "50 vragen over privacy",
                    FormattedIssueNumber = null,
                    FormattedPublicationDate = null
                };
                sourceItem.SourceTypes.Add("Naslagwerken");
                sources.Add(sourceItem);
                var response = new SourcesByAlertResponse { Status = ResponseStatus.Success, Sources = sources };
                return response;
            }
        }

        /// <summary>
        /// Gets the sources by alert response with no access.
        /// </summary>
        /// <value>
        /// The sources by alert response with no access.
        /// </value>
        public static SourcesByAlertResponse SourcesByAlertResponseWithNoAccess
        {
            get
            {
                var response = new SourcesByAlertResponse { Status = ResponseStatus.NoAccess };
                return response;
            }
        }

        /// <summary>
        /// Gets the add source on homepage response.
        /// </summary>
        /// <value>
        /// The add source on homepage response.
        /// </value>
        public static AddSourceOnHomepageResponse AddSourceOnHomepageResponse
        {
            get
            {
                var addSourceOnHomepageResponse = new AddSourceOnHomepageResponse();
                addSourceOnHomepageResponse.IsAddSourceOnHomepages.AddRange(new List<IsItemAddOnHomepageResponse> { new IsItemAddOnHomepageResponse { Id = 753, Name = "111", Status = ResponseStatus.SourceAlreadyExist }, new IsItemAddOnHomepageResponse { Id = 842, Name = "Test New Source", Status = ResponseStatus.SourceAlreadyExist }, new IsItemAddOnHomepageResponse { Id = 900, Name = "...1", Status = ResponseStatus.Confirm }, new IsItemAddOnHomepageResponse { Id = 1111, Name = "Tested Source's", Status = ResponseStatus.Confirm }, new IsItemAddOnHomepageResponse { Id = 1731, Name = "...10 Source", Status = ResponseStatus.Confirm } });
                return addSourceOnHomepageResponse;
            }
        }

        /// <summary>
        /// Gets the add source on homepage response.
        /// </summary>
        /// <value>
        /// The add source on homepage response.
        /// </value>
        public static AddSourceOnHomepageResponse AddSourceOnHomepageResponseNoAccess
        {
            get
            {
                return new AddSourceOnHomepageResponse { Status = ResponseStatus.NoAccess };
            }
        }

        /// <summary>
        /// Gets the selected dossier ids.
        /// </summary>
        /// <value>
        /// The selected dossier ids.
        /// </value>
        public static ICollection<int> SelectedSourceIds
        {
            get
            {
                var selectedSourceIdValue = new List<int>
                    {
                        842,
                        753,
                        900,
                        1111,
                        1731
                    };
                return selectedSourceIdValue;
            }
        }

        /// <summary>
        /// Gets the source option request.
        /// </summary>
        /// <value>
        /// The source option request.
        /// </value>
        private static SourceOptionViewModel SourceOptionRequest
        {
            get
            {
                var sourceOptionRequest = new SourceOptionViewModel
                {
                    UserId = TestUserData.UserId,
                    CompanyId = TestUserData.CompanyId,
                };
                sourceOptionRequest.SourceOptionMetadata.AddRange(new List<SourceOptionMetadata>
                {
                    new SourceOptionMetadata
                    {
                        DocumentId = "123154",DisplayCode ="DAR"
                    }
                });
                return sourceOptionRequest;
            }
        }

        /// <summary>
        /// Gets the source option response.
        /// </summary>
        /// <value>
        /// The source option response.
        /// </value>
        private static SourceOptionResponse SourceOptionResponse
        {
            get
            {
                var sourceOptionResponse = new SourceOptionResponse();
                sourceOptionResponse.SourceOptionResponseMetadata.AddRange(new List<SourceOptionResponseMetadata>
                {
                    new SourceOptionResponseMetadata
                    {
                        DisplayCode = "Compendium erfrecht" ,DocumentId = "20356730" , SourceId = 2368, IsBook = true, IsFallbackOn = true, ShowAlertLink = true
                    }
                });
                return sourceOptionResponse;
            }
        }

        /// <summary>
        /// Gets the add catalog on homepage response no access.
        /// </summary>
        /// <value>
        /// The add catalog on homepage response no access.
        /// </value>
        public static AddCatalogOnHomepageResponse AddCatalogOnHomepageResponseNoAccess
        {
            get
            {
                return new AddCatalogOnHomepageResponse { Status = ResponseStatus.NoAccess };
            }
        }

        /// <summary>
        /// Gets the add catalog on homepage response.
        /// </summary>
        /// <value>
        /// The add catalog on homepage response.
        /// </value>
        public static AddCatalogOnHomepageResponse AddCatalogOnHomepageResponse
        {
            get
            {
                var addCatalogOnHomepageResponse = new AddCatalogOnHomepageResponse
                {
                    IsCatalogAddedOnHomepages = new IsItemAddOnHomepageResponse
                    {
                        Id = 753,
                        Name = "Test New Catalog",
                        Status = ResponseStatus.Confirm
                    }
                };
                return addCatalogOnHomepageResponse;
            }
        }

        /// <summary>
        /// Gets the source auto complete suggestions.
        /// </summary>
        /// <value>
        /// The source auto complete suggestions.
        /// </value>
        public static ICollection<AutoCompleteGroup> SourceAutoCompleteSuggestions
        {
            get
            {
                var sourceAutoCompleteList = new List<AutoCompleteGroup>();
                var sourceAutoComplete = new AutoCompleteGroup
                {
                    Name = AutoCompleteCategory.SourceTitle
                };
                var sourceAutoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_SOURCE_000003156",
                    Suggestion = "Brand & Brandweer"
                };
                var sourceAutoCompleteSuggestions = new List<AutoCompleteSuggestion> { sourceAutoCompleteSuggestion };
                sourceAutoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_SOURCE_000002900",
                    Suggestion = "Brandweer"
                };
                sourceAutoCompleteSuggestions.Add(sourceAutoCompleteSuggestion);
                sourceAutoComplete.AutoCompleteSuggestions.AddRange(sourceAutoCompleteSuggestions);
                sourceAutoCompleteList.Add(sourceAutoComplete);
                sourceAutoComplete = new AutoCompleteGroup
                {
                    Name = AutoCompleteCategory.Series
                };
                sourceAutoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_SERIES_000000045",
                    Suggestion = "Fed Fiscale Brochures"
                };
                sourceAutoCompleteSuggestions = new List<AutoCompleteSuggestion> { sourceAutoCompleteSuggestion };
                sourceAutoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_SERIES_000000168",
                    Suggestion = "Sociaalrechtelijke Brochures"
                };
                sourceAutoCompleteSuggestions.Add(sourceAutoCompleteSuggestion);
                sourceAutoComplete.AutoCompleteSuggestions.AddRange(sourceAutoCompleteSuggestions);
                sourceAutoCompleteList.Add(sourceAutoComplete);
                return sourceAutoCompleteList;
            }
        }

        /// <summary>
        /// Gets the source and catalog alert replay request.
        /// </summary>
        /// <value>
        /// The source and catalog alert replay request.
        /// </value>
        private static SourceAndCatalogAlertReplayRequest SourceAndCatalogAlertReplayRequest
        {
            get
            {
                var request = new SourceAndCatalogAlertReplayRequest
                {
                    Sort = SourceSortOrder.PublicationDate,
                    UserId = 1,
                    AlertSearch = new AlertSearch
                    {
                        ViewId = "2c8e2c2a-7fb6-4a2a-ae35-486534caa867"
                    },
                    StartOffset = 0,
                    SearchOption = new SearchOption
                    {
                        IncludeSearchTypeInUrl = true
                    },
                    SearchText = "Wetten.nl (wetten.nl)"
                };
                return request;
            }
        }

        #endregion
    }
}