using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Nps;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Lexicon;
using LI.Model.BusinessModel.Search.QueryAssistant;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.Search.Suggestion;
using LI.Model.BusinessModel.SearchV2;
using LI.Model.BusinessModel.SearchV2.Profile;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Library;
using LI.ServiceProxy.PersonalHomepage;
using LI.ServiceProxy.Search;
using LI.ServiceProxy.User;
using LI.Web.Controllers.Search;
using LI.Web.Core.Features;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Logging;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Document;
using LI.Web.ViewModel.Lexicon;
using LI.Web.ViewModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using DecafMetadata = LI.Model.BusinessModel.Documents.DecafMetadata;
using ICustomFilterServiceProxy = LI.ServiceProxy.Search.ICustomFilterServiceProxy;
using SearchRequest = LI.Web.Model.SearchRequest;
using SearchRequestViewModel = LI.Web.ViewModel.Search.SearchRequestViewModel;
using SearchResultViewModel = LI.Web.ViewModel.Search.SearchResultViewModel;
using WebConstants = LI.Web.Core.General.WebConstants;

namespace LI.Web.Test.Controllers.Search
{
    /// <summary>
    /// Search controller test class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class SearchControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SearchController _target;

        /// <summary>
        /// The mock text search service proxy
        /// </summary>
        private ITextSearchServiceProxy _mockTextSearchServiceProxy;

        /// <summary>
        /// The mock logging manager
        /// </summary>
        private ILoggingManager _mockLoggingManager;

        /// <summary>
        /// The mock document preview service proxy
        /// </summary>
        private IDocumentPreviewServiceProxy _mockDocumentPreviewServiceProxy;

        /// <summary>
        /// The mock custom filter service proxy
        /// </summary>
        private ICustomFilterServiceProxy _mockCustomFilterServiceProxy;

        /// <summary>
        /// The mock profile service proxy
        /// </summary>
        private IProfileServiceProxy _mockProfileServiceProxy;

        /// <summary>
        /// The mock alert service proxy
        /// </summary>
        private IAlertServiceProxy _mockAlertServiceProxy;

        /// <summary>
        /// The moc document visited service proxy
        /// </summary>
        private IDocumentVisitedServiceProxy _mocDocumentVisitedServiceProxy;

        /// <summary>
        /// The mock homepage source service proxy
        /// </summary>
        private IHomepageSourceServiceProxy _mockHomepageSourceServiceProxy;

        /// <summary>
        /// The mock document option service proxy
        /// </summary>
        private IDocumentOptionServiceProxy _mockDocumentOptionServiceProxy;

        /// <summary>
        /// The mock term suggestion service proxy
        /// </summary>
        private ITermSuggestionServiceProxy _mockTermSuggestionServiceProxy;

        /// <summary>
        /// The mock visited source
        /// </summary>
        private IVisitedSource _mockVisitedSource;

        /// <summary>
        /// The mock special feature search service proxy
        /// </summary>
        private ISpecialFeatureSearchServiceProxy _mockSpecialFeatureSearchServiceProxy;

        /// <summary>
        /// The mock document bookmark service proxy
        /// </summary>
        private IDocumentBookmarkServiceProxy _mockDocumentBookmarkServiceProxy;

        /// <summary>
        /// The mock user preferences service proxy
        /// </summary>
        private IUserPreferencesServiceProxy _mockUserPreferencesServiceProxy;

        /// <summary>
        /// The mock NPS feedback campaign manager
        /// </summary>
        private INpsFeedbackCampaignManager _mockNpsFeedbackCampaignManager;

        /// <summary>
        /// The mock library catalog service proxy
        /// </summary>
        private ILibraryCatalogServiceProxy _mockLibraryCatalogServiceProxy;

        /// <summary>
        /// The mock decaf information service proxy
        /// </summary>
        private IDecafInformationServiceProxy _mockDecafInformationServiceProxy;

        /// <summary>
        /// The mock dossier management service proxy
        /// </summary>
        private IDossierManagementServiceProxy _mockDossierManagementServiceProxy;

        /// <summary>
        /// The mock feature law document open preference
        /// </summary>
        private IFeature _mockFeatureLawDocumentOpenPreference;

        /// <summary>
        /// The mock feature enhanced jurisprudence viewer
        /// </summary>
        private IFeature _mockFeatureEnhancedJurisprudenceViewer;

        /// <summary>
        /// The mock feature InView label change
        /// </summary>
        private IFeature _mockFeatureInViewLabelChange;

        /// <summary>
        /// The mock feature justibot
        /// </summary>
        private IFeature _mockFeatureJustibot;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockTextSearchServiceProxy = MockRepository.GenerateMock<ITextSearchServiceProxy>();
            _mockLoggingManager = MockRepository.GenerateMock<ILoggingManager>();
            _mockDocumentPreviewServiceProxy = MockRepository.GenerateMock<IDocumentPreviewServiceProxy>();
            _mockCustomFilterServiceProxy = MockRepository.GenerateMock<ICustomFilterServiceProxy>();
            _mockProfileServiceProxy = MockRepository.GenerateMock<IProfileServiceProxy>();
            _mockAlertServiceProxy = MockRepository.GenerateMock<IAlertServiceProxy>();
            _mocDocumentVisitedServiceProxy = MockRepository.GenerateMock<IDocumentVisitedServiceProxy>();
            _mockHomepageSourceServiceProxy = MockRepository.GenerateMock<IHomepageSourceServiceProxy>();
            _mockDocumentOptionServiceProxy = MockRepository.GenerateMock<IDocumentOptionServiceProxy>();
            _mockVisitedSource = MockRepository.GenerateMock<IVisitedSource>();
            _mockTermSuggestionServiceProxy = MockRepository.GenerateMock<ITermSuggestionServiceProxy>();
            _mockSpecialFeatureSearchServiceProxy = MockRepository.GenerateMock<ISpecialFeatureSearchServiceProxy>();
            _mockDocumentBookmarkServiceProxy = MockRepository.GenerateMock<IDocumentBookmarkServiceProxy>();
            _mockUserPreferencesServiceProxy = MockRepository.GenerateMock<IUserPreferencesServiceProxy>();
            _mockNpsFeedbackCampaignManager = MockRepository.GenerateMock<INpsFeedbackCampaignManager>();
            _mockLibraryCatalogServiceProxy = MockRepository.GenerateMock<ILibraryCatalogServiceProxy>();
            _mockDecafInformationServiceProxy = MockRepository.GenerateMock<IDecafInformationServiceProxy>();
            _mockDossierManagementServiceProxy = MockRepository.GenerateMock<IDossierManagementServiceProxy>();
            _target = new SearchController
            {
                TextSearchService = _mockTextSearchServiceProxy,
                LogManager = _mockLoggingManager,
                DocumentPreviewService = _mockDocumentPreviewServiceProxy,
                CustomFilterService = _mockCustomFilterServiceProxy,
                SearchProfileService = _mockProfileServiceProxy,
                AlertService = _mockAlertServiceProxy,
                DocumentVisitedService = _mocDocumentVisitedServiceProxy,
                ResourceManager = new SearchResultResourceManager
                {
                    WebContentService = MockWebContentServiceProxy
                },
                HomepageSourceService = _mockHomepageSourceServiceProxy,
                DocumentOptionService = _mockDocumentOptionServiceProxy,
                VisitedSource = _mockVisitedSource,
                LoggingService = MockLoggingServiceProxy,
                TermSuggestionServiceProxy = _mockTermSuggestionServiceProxy,
                SpecialFeatureSearchServiceProxy = _mockSpecialFeatureSearchServiceProxy,
                DocumentBookmarkService = _mockDocumentBookmarkServiceProxy,
                UserPreferencesServiceProxy = _mockUserPreferencesServiceProxy,
                NpsFeedbackCampaignManager = _mockNpsFeedbackCampaignManager,
                LibraryCatalogServiceProxy = _mockLibraryCatalogServiceProxy,
                DecafInformationService = _mockDecafInformationServiceProxy,
                DossierManagementServiceProxy = _mockDossierManagementServiceProxy
            };
            CommonFunction.NpsFeedbackCampaignManager = MockNpsFeedbackCampaignManager;
            _mockFeatureLawDocumentOpenPreference = MockRepository.GenerateMock<IFeature>();
            CommonFunction.LawDocumentOpenPreference = _mockFeatureLawDocumentOpenPreference;
            _mockFeatureEnhancedJurisprudenceViewer = MockRepository.GenerateMock<IFeature>();
            CommonFunction.EnhancedJurisprudenceViewer = _mockFeatureEnhancedJurisprudenceViewer;
            _mockFeatureInViewLabelChange = MockRepository.GenerateMock<IFeature>();
            CommonFunction.InViewLabelChangeFeature = _mockFeatureInViewLabelChange;
            _mockFeatureJustibot = MockRepository.GenerateMock<IFeature>();
            CommonFunction.JustiBot = _mockFeatureJustibot;
            InitializeController(_target);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
            _target.Dispose();
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Test Index method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht<"
            };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, viewModel.SearchRequest.Sort);
            Assert.AreEqual(27, viewModel.NavigationLabels.Count);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
        }

        /// <summary>
        /// Scenario: Test Index method for comprehensive search
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForComprehensiveSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht<",
                SearchType = WebConstants.SearchType.ComprehensiveSearch
            };
            var advanceFilters = new List<AdvanceFilterViewModel> { new AdvanceFilterViewModel() };
            advanceFilters[0].Filters.Add("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak$$1|015_Europa|000_Internationaal");
            _target.TempData[GeneralTempDataKeyName.AdvanceFilters] = advanceFilters;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.AreEqual(WebConstants.SearchType.ComprehensiveSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, viewModel.SearchRequest.Sort);
            Assert.AreEqual(27, viewModel.NavigationLabels.Count);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            Assert.AreEqual("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak$$1|015_Europa|000_Internationaal", viewModel.SearchRequest.AdvanceSearch.AdvanceFilters.ElementAt(0).Filters.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test Index method with advance search
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexWithAdvanceSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht<",
                TitleSearchText = "auto<",
                AuthorSearchText = "john<",
                DateFilterField = "DateAdded",
                DateFilterStartValue = "02-04-2017",
                IsBooleanWildcardSearch = true,
                SearchType = WebConstants.SearchType.ComprehensiveSearch
            };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.AreEqual(WebConstants.SearchType.ComprehensiveSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, viewModel.SearchRequest.Sort);
            Assert.AreEqual(27, viewModel.NavigationLabels.Count);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            Assert.IsNotNull(viewModel.SearchRequest.AdvanceSearch);
            Assert.AreEqual("auto", viewModel.SearchRequest.AdvanceSearch.TitleSearchText);
            Assert.AreEqual("john", viewModel.SearchRequest.AdvanceSearch.AuthorSearchText);
            Assert.AreEqual("DateAdded", viewModel.SearchRequest.AdvanceSearch.DateFilterField);
            Assert.AreEqual("02-04-2017", viewModel.SearchRequest.AdvanceSearch.DateFilterStartValue);
            Assert.AreEqual(string.Empty, viewModel.SearchRequest.AdvanceSearch.DateFilterEndValue);
            Assert.IsTrue(viewModel.SearchRequest.AdvanceSearch.IsBooleanWildcardSearch);
        }

        /// <summary>
        /// Scenario: Test Index method with advance search and invalid author search
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexWithAdvanceSearchAndInvalidAuthorSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                AuthorSearchText = "j"
            };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.AreEqual(WebConstants.SearchType.ComprehensiveSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, viewModel.SearchRequest.Sort);
            Assert.AreEqual(27, viewModel.NavigationLabels.Count);
            Assert.AreEqual(TextResources.ComprehensiveSearchInvalidAuthorText, viewModel.ValidationMessage);
            Assert.IsNotNull(viewModel.SearchRequest.AdvanceSearch);
            Assert.AreEqual("j", viewModel.SearchRequest.AdvanceSearch.AuthorSearchText);
        }

        /// <summary>
        /// Scenario: Test Index method for Source search
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForSourceSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchType = WebConstants.SearchType.SourcesSearch,
                Sources = new List<string> { "NJ" }
            };
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            SessionManager.LogVisitedDocumentAndSource = true;
            _mockVisitedSource.Expect(x => x.LogUsageForVisitedSource(new List<string> { "NJ" })).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(request.Sources.Count, viewModel.SearchRequest.Sources.Count);
            Assert.AreEqual(WebConstants.SearchType.SourcesSearch, viewModel.SearchRequest.SearchType);
            Assert.IsNull(viewModel.ValidationMessage);
            _mockVisitedSource.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test Index method for Source search without source.
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForSourceSearchWithoutSourcesTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchType = WebConstants.SearchType.SourcesSearch
            };
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, viewModel.SearchRequest.Sort);
            Assert.AreEqual(27, viewModel.NavigationLabels.Count);
        }

        /// <summary>
        /// Scenario: Test Index method for search with source only.
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForSearchWithSourcesTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                Sources = new List<string> { "NJ" }
            };
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(request.Sources.Count, viewModel.SearchRequest.Sources.Count);
            Assert.AreEqual(WebConstants.SearchType.SourcesSearch, viewModel.SearchRequest.SearchType);
            Assert.IsNull(viewModel.ValidationMessage);
            _mockVisitedSource.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test Index method for Internal content search to check un-authorized access.
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForInternalContentWithUnauthorizedAccessTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchType = WebConstants.SearchType.InternalContents
            };

            //Act
            var actual = _target.Index(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index method for library catalog search to check un-authorized access.
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForLibraryCatalogWithUnauthorizedAccessTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchType = WebConstants.SearchType.LibraryCatalog
            };

            //Act
            var actual = _target.Index(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index method for search with source only.
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForLibraryCatalogSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchType = WebConstants.SearchType.LibraryCatalog
            };
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string> { UserRole.LibraryCatalogAdministrator };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebConstants.SearchType.LibraryCatalog, viewModel.SearchRequest.SearchType);
            Assert.IsNull(viewModel.ValidationMessage);
        }

        /// <summary>
        /// Scenario: Test Index method for special feature search where search type not set correctly
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexForSpecialFeatureSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SpecialFeatureDocumentId = "2432535",
                SpecialFeatureName = SpecialFeatureLinkType.LawHistory,
                SearchType = WebConstants.SearchType.BasicSearch,
                BackUrl = "https://localhost/LIWeb/documents/13745137?srcfrm=basic+search&docindex=1&stext=gw"
            };
            SessionManager.UserId = 114907;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.SearchRequest);
            Assert.IsNotNull(viewModel.SearchRequest.SpecialFeatureSearch);
            Assert.AreEqual("2432535", viewModel.SearchRequest.SpecialFeatureSearch.DocumentId);
            Assert.AreEqual(SpecialFeatureLinkType.LawHistory, viewModel.SearchRequest.SpecialFeatureSearch.SpecialFeatureName);
            Assert.AreEqual(WebConstants.SearchType.ParliamentHistorySearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(SpecialFeatureSearchSortOrder.Default, viewModel.SearchRequest.Sort);
            Assert.AreEqual("https://localhost/LIWeb/documents/13745137?srcfrm=basic+search&docindex=1&stext=gw", viewModel.SearchRequest.BackUrl);
        }

        /// <summary>
        /// Scenario: Test Index method for special feature search
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexForSpecialFeatureSearchWithoutSearchTypeTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SpecialFeatureDocumentId = "2432535",
                SpecialFeatureName = SpecialFeatureLinkType.LawHistory,
                BackUrl = "https://localhost/LIWeb/documents/13745137?srcfrm=basic+search&docindex=1&stext=gw"
            };
            SessionManager.UserId = 114907;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.SearchRequest);
            Assert.IsNotNull(viewModel.SearchRequest.SpecialFeatureSearch);
            Assert.AreEqual("2432535", viewModel.SearchRequest.SpecialFeatureSearch.DocumentId);
            Assert.AreEqual(SpecialFeatureLinkType.LawHistory, viewModel.SearchRequest.SpecialFeatureSearch.SpecialFeatureName);
            Assert.AreEqual(WebConstants.SearchType.ParliamentHistorySearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(SpecialFeatureSearchSortOrder.Default, viewModel.SearchRequest.Sort);
            Assert.AreEqual("https://localhost/LIWeb/documents/13745137?srcfrm=basic+search&docindex=1&stext=gw", viewModel.SearchRequest.BackUrl);
        }

        /// <summary>
        /// Scenario: Test Index method for replay
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexForReplayTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                ViewId = "243gd-gdg25-fffhd-gdhsf-3j6865"
            };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.SearchRequest);
            Assert.AreEqual("243gd-gdg25-fffhd-gdhsf-3j6865", viewModel.SearchRequest.ViewId);
            Assert.AreEqual(TextSearchSortOrder.PublicationDateAsc, viewModel.SearchRequest.Sort);
        }

        /// <summary>
        /// Scenario: Test Index method for special feature search alert
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexForSpecialFeatureSearchAlertTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                AlertId = 55553,
                ExecutionMode = AwarenessExecutionMode.All
            };
            _mockAlertServiceProxy.Expect(x => x.GetAlertDetails(1, 1)).Return(new AlertDetails
            {
                SearchType = LI.Core.Common.Constants.SearchType.ParliamentHistory
            }).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.SearchRequest);
            Assert.AreEqual(55553, viewModel.SearchRequest.AlertId);
            Assert.AreEqual(WebConstants.SearchType.ParliamentHistorySearch, viewModel.SearchRequest.SearchTypeOfAlert);
            Assert.AreEqual(AwarenessExecutionMode.All, viewModel.SearchRequest.ExecutionMode);
            Assert.AreEqual(SpecialFeatureSearchSortOrder.Default, viewModel.SearchRequest.Sort);
        }

        /// <summary>
        /// Scenario: Test Index method for source alert
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexForSourceAlertTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                AlertId = 55553,
                ExecutionMode = AwarenessExecutionMode.All
            };
            _mockAlertServiceProxy.Expect(x => x.GetAlertDetails(1, 1)).Return(new AlertDetails
            {
                SearchType = LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron
            }).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.SearchRequest);
            Assert.AreEqual(55553, viewModel.SearchRequest.AlertId);
            Assert.AreEqual(WebConstants.SearchType.SourcesSearch, viewModel.SearchRequest.SearchTypeOfAlert);
            Assert.AreEqual(AwarenessExecutionMode.All, viewModel.SearchRequest.ExecutionMode);
            Assert.AreEqual(SourceSearchSortOrder.PublicationDateDesc, viewModel.SearchRequest.Sort);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "recht",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/LIWeb/search?q=recht",
            };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.AreEqual(false, viewModel.ShowExpandEcliGroupWarning);
            Assert.AreEqual(false, viewModel.ShowExpandBookGroupWarning);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method with expand group
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithEcliGroupFilterTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "recht",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                IsNewSearch = true,
                CurrentUrl = "https://localhost/LIWeb/search?q=recht&fq=Search2_FC:ECLI#ECLI\\:NL\\:HR\\:2015\\:3299"
            };
            request.Filters.Add("Search2_FC:ECLI#ECLI\\:NL\\:HR\\:2015\\:3299");
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.AreEqual(true, viewModel.ShowExpandEcliGroupWarning);
            Assert.AreEqual(false, viewModel.ShowExpandBookGroupWarning);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method with expand group
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithBookGroupFilterTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "recht",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                IsNewSearch = true,
                CurrentUrl = "https://localhost/LIWeb/search?q=recht&fq=Search2_FC:BOOK#2|650_Modellen|250_FiscaalTotaal|250_FiscaalTotaal - Tools and Checklists"
            };
            request.Filters.Add("Search2_FC:BOOK#2|650_Modellen|250_FiscaalTotaal|250_FiscaalTotaal - Tools and Checklists");
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.AreEqual(false, viewModel.ShowExpandEcliGroupWarning);
            Assert.AreEqual(true, viewModel.ShowExpandBookGroupWarning);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method with advance search
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithAdvanceSearchTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "recht",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.ComprehensiveSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/LIWeb/search?q=recht",
                AdvanceSearch = new AdvanceSearchViewModel
                {
                    TitleSearchText = "recht",
                    DateFilterField = "DateAdded",
                    DateFilterEndValue = "23-11-2016"
                }
            };
            request.AdvanceSearch.AdvanceFilters.AddRange(new List<AdvanceFilterViewModel> { new AdvanceFilterViewModel() });
            request.AdvanceSearch.AdvanceFilters.ElementAt(0).Filters.Add("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak$$1|015_Europa|000_Internationaal");
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method null
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithNullTest()
        {
            //Act
            var actual = _target.SearchDocuments(null);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(false, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ValidationMessage);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(null, viewModel.SearchResponse);
        }

        /// <summary>
        /// Scenario: Test SearchDocument when exception
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWhenExceptionTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "recht",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/LIWeb/search?q=recht"
            };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Throw(new HttpException("test")).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKeys(null)).Return(new Dictionary<string, string>
            {
                {ContentKey.SearchResultErrorDescription, "test"}
            }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(false, viewModel.IsSuccess);
            Assert.IsTrue(viewModel.ErrorMessage.IndexOf("test", StringComparison.Ordinal) > -1);
            Assert.IsNull(viewModel.SearchResponse);
        }

        /// <summary>
        /// Scenario: Test SearchDocument when exception in spellcheck
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentExceptionInSpellcheckTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "recht",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/LIWeb/search?q=recth *fiits* indaa"
            };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetSuggestions(null)).Throw(new HttpException("test")).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
        }

        /// <summary>
        /// Scenario: Test SearchDocument spellcheck with invalid search text
        /// Expectation:Result should match with expected and spellcheck service should not execute.
        /// </summary>
        [TestMethod]
        public void SearchDocumentSpellcheckWithInvalidSearchTextTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "*",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/LIWeb/search?q=*"
            };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetSuggestions(null)).Return(new SpellcheckResult()).IgnoreArguments().Repeat.Never();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            _mockTextSearchServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test SearchDocument spellcheck with Filters
        /// Expectation:Result should match with expected and spellcheck service should not execute.
        /// </summary>
        [TestMethod]
        public void SearchDocumentSpellcheckWithFiltersTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "*",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/LIWeb/search?q=*"
            };
            request.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|010_Nederland|100_Overig" });
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetSuggestions(null)).Return(new SpellcheckResult()).IgnoreArguments().Repeat.Never();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            _mockTextSearchServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test SearchDocument method with special feature search
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithSpecialFeatureTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SpecialFeatureSearch = new SpecialFeatureSearchViewModel
                {
                    DocumentId = "35336366",
                    SpecialFeatureName = SpecialFeatureLinkType.LawHistory
                },
                StartOffset = 0,
                SearchType = WebConstants.SearchType.ParliamentHistorySearch,
                Sort = SpecialFeatureSearchSortOrder.Default
            };
            _mockSpecialFeatureSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method with Ecli special feature search
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithEcliSpecialFeatureTest()
        {
            //Arrange
            var actualPreventGrouping = false;
            var request = new SearchRequestViewModel
            {
                SpecialFeatureSearch = new SpecialFeatureSearchViewModel
                {
                    DocumentId = "35336366",
                    SpecialFeatureName = SpecialFeatureLinkType.Ecli
                },
                StartOffset = 0,
                SearchType = WebConstants.SearchType.ParliamentHistorySearch,
                Sort = SpecialFeatureSearchSortOrder.Default
            };
            _mockSpecialFeatureSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                actualPreventGrouping = searchRequest.SearchOption.PreventGrouping;
                return true;
            }));

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsTrue(actualPreventGrouping);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method with alert from PHP
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithAlertFromPersonalHomepageTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                AlertId = 35355,
                ExecutionMode = AwarenessExecutionMode.All,
                StartOffset = 0,
                InitiatedFrom = RequestInitiator.PersonalHomepage,
                LastSearchDate = new DateTime(2019, 1, 21, 5, 23, 34, DateTimeKind.Unspecified)
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = LI.Core.Common.Constants.SearchType.Basic };
            _mockTextSearchServiceProxy.Expect(x => x.ExecuteAlert(null)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual("Eenvoudig", viewModel.SearchResponse.AlertDetail.SearchType);
        }

        /// <summary>
        /// Scenario: Test library catalog search.
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithLibraryCatalogSearchTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "Kluwer",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.LibraryCatalog,
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            var isLibraryCatalogSearch = false;
            SessionManager.UserRoles = new List<string> { UserRole.LibraryCatalogAdministrator };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(GetLibraryCatalogSearchResponse()).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                isLibraryCatalogSearch = searchRequest.SearchOption.IsLibraryCatalogSearch;
                return true;
            }));

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsTrue(isLibraryCatalogSearch);
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(2, viewModel.SearchResponse.Count);
            Assert.IsTrue(viewModel.SearchResponse.Documents.Select(x => x.ResultDocumentType).All(x => string.Equals(ResultDocumentType.Catalog, x, StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>
        /// Scenario: Test SearchDocument method for library catalog search and CheckIn filter
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentForLibraryCatalogSearchAndCheckInFilterTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                StartOffset = 0,
                SearchType = WebConstants.SearchType.LibraryCatalog,
                CatalogFilter = CatalogFilter.CheckIn,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/liweb/administrator/librarycatalogs/?sort=RELEVANCE_DESC",
            };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCheckInDocumentIds(1, false)).Return(new List<string> { "12345", "56789", "23456" }).IgnoreArguments();
            SessionManager.UserRoles = new List<string>() { UserRole.LibraryCatalogAdministrator };

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ValidationMessage);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.AreEqual(false, viewModel.ShowExpandEcliGroupWarning);
            Assert.AreEqual(false, viewModel.ShowExpandBookGroupWarning);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method for library catalog search and Checkout filter
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentForLibraryCatalogSearchAndCheckoutFilterTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                StartOffset = 0,
                SearchType = WebConstants.SearchType.LibraryCatalog,
                CatalogFilter = CatalogFilter.Checkout,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/liweb/administrator/librarycatalogs/?sort=RELEVANCE_DESC",
            };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCheckoutDocumentIds(1, false)).Return(new List<string> { "12345", "56789", "23456" }).IgnoreArguments();
            SessionManager.UserRoles = new List<string>() { UserRole.LibraryCatalogAdministrator };

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ValidationMessage);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.AreEqual(false, viewModel.ShowExpandEcliGroupWarning);
            Assert.AreEqual(false, viewModel.ShowExpandBookGroupWarning);
        }

        /// <summary>
        /// Scenario: Test GetSearchType method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetSearchTypeTest()
        {
            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("GetSearchType", new object[] { null, null, null }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, actual);
        }

        /// <summary>
        /// Scenario: Test GetSearchType method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetSearchTypeAsSourceSearchTest()
        {
            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("GetSearchType", new object[] { null, new List<string> { "NJ" }, null }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(WebConstants.SearchType.SourcesSearch, actual);
        }

        /// <summary>
        /// Scenario: Test GetSearchType method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetSearchTypeAsBasicSearchWithoutSourcesTest()
        {
            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("GetSearchType", new object[] { WebConstants.SearchType.SourcesSearch, null, null }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, actual);
        }

        /// <summary>
        /// Scenario: Test GetSearchType method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetSearchTypeAsSourceSearchWithInvalidSearchTypeTest()
        {
            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("GetSearchType", new object[] { WebConstants.SearchType.BasicSearch, new List<string> { "NJ" }, null }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(WebConstants.SearchType.SourcesSearch, actual);
        }

        /// <summary>
        /// Scenario: Test GetSearchType with invalid search type
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetSearchTypeWithInvalidSearchTypeTest()
        {
            //Arrange
            var searchType = "abc";

            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("GetSearchType", new object[] { searchType, null, null }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, actual);
        }

        /// <summary>
        /// Scenario: Test GetSortingPreference method with score
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetSortingPreferenceWithScoreTest()
        {
            //Arrange
            SessionManager.SortingPreference = "score";

            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("GetSortingPreference", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, actual);
        }

        /// <summary>
        /// Scenario: Test GetSortingPreference method with PublicationDate
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetSortingPreferenceWithPublicationDateTest()
        {
            //Arrange
            SessionManager.SortingPreference = "PublicationDate";

            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("GetSortingPreference", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(TextSearchSortOrder.PublicationDateDesc, actual);
        }

        /// <summary>
        /// Scenario: Test GetSortingPreference method with EnactmentDate
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetSortingPreferenceWithEnactmentDateTest()
        {
            //Arrange
            SessionManager.SortingPreference = "EnactmentDate";

            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("GetSortingPreference", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(TextSearchSortOrder.EnactmentDateDesc, actual);
        }

        /// <summary>
        /// Scenario: Test GetSortingPreference method with PublicationDate Asc
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetSortingPreferenceWithPublicationDateAscTest()
        {
            //Arrange
            SessionManager.SortingPreference = "PublicationDate Asc";

            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("GetSortingPreference", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(TextSearchSortOrder.PublicationDateAsc, actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentPreview method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetDocumentPreviewTest()
        {
            //Arrange
            var request = new PreviewRequestViewModel
            {
                DocumentId = "8425624",
                DocumentIndex = 1,
                SearchType = "bs",
                SearchText = "recht"
            };
            SessionManager.UserRoles = new List<string>() { UserRole.CompanyAdministrator };
            var previewResponse = new PreviewResponse
            {
                Title = "Grondwet",
                Summary = "NTER n nummer 9 n september 2007174 HERZIENING EU-VERDRAGEN Besluiten EU De Europese Grondwet is dood – leve de Europese Grondwet Mr. R. Barents T ijdens de vergadering van de Europese Raad van 21 en 22 juni 2007 is door de 27 lidstaten overeen- stemming bereikt over de elementen van een nieuw verdrag dat in de plaats moet komen van de Europese Grondwet. De ratificatie van de Grondwet vormde, na de negatief uitgevallen referenda in Frankrijk en Nederland, geen haalbare optie meer. De ratificatie van de Grondwet vormde, na de negatief uitgevallen referenda in Frankrijk en Nederland, geen haalbare optie meer",
                WithoutFallbackUrl = "documents/13745137?srcfrm=basic+search&fb=0",
                WithoutHighlightingUrl = "documents/13745137?hl=0",
                PermalinkUrl = "documents/13745137",
                IsLawBrowserDocument = true,
                Metadata = new List<PreviewMetadata>
                {
                    new PreviewMetadata
                    {
                        Key = "Juridiction",
                        Label = "Jurisdictie",
                        Value = "Nederland",
                      },
                      new PreviewMetadata
                    {
                        Key = PreviewMetadataKey.SearchNumbers,
                        Label ="SEARCH_NUMBERS",
                        Value = "USZ-1073,112018/22,12654"
                    }
                },
                RelatedDossiers = new List<RelatedDossier>
                {
                    new RelatedDossier
                    {
                        Id = 223,
                        Name = "Test1"
                    }
                }
            };
            previewResponse.Snippets.AddRange(new List<string>
            {
                                    "GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.",
                                    "deze wijze worden gepubliceerd. BESTUUR & <em>RECHT</em> . Gemeenteblad. Overige overheidsinformatie . Websites. Overheid.nl - Lagere overheden . Gmb. 2018, 86382 . Gemeenteblad. Overige overheidsinformatie . Bestuur (Organisatie en beleid) . BESTUUR & <em>RECHT</em>."
                                });
            _mockDocumentPreviewServiceProxy.Expect(x => x.GetPreview(null)).Return(previewResponse).IgnoreArguments();
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as PreviewViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(previewResponse.Title, viewModel.Title);
            Assert.AreEqual("NTER n nummer 9 n september 2007174 HERZIENING EU-VERDRAGEN Besluiten EU De Europese Grondwet is dood – leve de Europese Grondwet Mr. R. Barents T ijdens de vergadering van de Europese Raad van 21 en 22 juni 2007 is door de 27 lidstaten overeen- stemming bereikt over de elementen van een nieuw verdrag dat in de plaats moet komen van de Europese Grondwet. De ratificatie van de Grondwet vormde, na de negatief uitgevallen referenda in Frankrijk en Nederland, geen haalbare optie meer. De ratificatie[...]", viewModel.Summary);
            Assert.AreEqual("NTER n nummer 9 n september 2007174 HERZIENING EU-VERDRAGEN Besluiten EU De Europese Grondwet is dood – leve de Europese Grondwet Mr. R. Barents T ijdens de vergadering van de Europese Raad van 21 en [...]", viewModel.TruncatedSummary);
            Assert.AreEqual(true, viewModel.IsDisplayMoreSummaryLink);
            Assert.AreEqual(previewResponse.RelatedDossiers.Count, viewModel.RelatedDossiers.Count);
            Assert.AreEqual(false, viewModel.IsDisplayMoreDossierLink);
            Assert.AreEqual(previewResponse.IsLawBrowserDocument, viewModel.IsLawBrowserDocument);
            Assert.AreEqual(previewResponse.PermalinkUrl, viewModel.PermalinkUrl);
            Assert.AreEqual(previewResponse.WithoutFallbackUrl, viewModel.WithoutFallbackUrl);
            Assert.AreEqual(previewResponse.Snippets.Count, viewModel.Snippets.Count);
            Assert.AreEqual("documents/13745137?hl=0", viewModel.WithoutHighlightingUrl);
            Assert.AreEqual(previewResponse.Metadata.FirstOrDefault(), viewModel.Metadata.FirstOrDefault(x => x.Key.Equals("Juridiction")));
            SessionManager.UserRoles.Clear();
        }

        /// <summary>
        /// Scenario: Test GetDocumentPreviewWhenUserRoleIsLegalIntelligenceDeveloper method when user role is LegalIntelligence Developer.
        /// Expectation:Result should match with expected metadata.
        /// </summary>
        [TestMethod]
        public void GetDocumentPreviewWhenUserRoleIsLegalIntelligenceDeveloperTest()
        {
            //Arrange
            var request = new PreviewRequestViewModel
            {
                DocumentId = "8425624",
                DocumentIndex = 1,
                SearchType = "bs"
            };
            SessionManager.UserRoles = new List<string>() { UserRole.CompanyAdministrator, UserRole.LegalIntelligenceDeveloper };
            var previewResponse = new PreviewResponse
            {
                Metadata = new List<PreviewMetadata>
                {
                    new PreviewMetadata
                    {
                        Key = "Juridiction",
                        Label = "Jurisdictie",
                        Value = "Nederland",
                     },
                      new PreviewMetadata
                    {
                        Key = PreviewMetadataKey.SearchNumbers,
                        Label = "SearchNumbers",
                        Value = "USZ-1073,112018/22,12654"
                    }
                }
            };
            _mockDocumentPreviewServiceProxy.Expect(x => x.GetPreview(null)).Return(previewResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as PreviewViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(previewResponse.Metadata.LastOrDefault(), viewModel.Metadata.LastOrDefault(x => x.Key.Equals(PreviewMetadataKey.SearchNumbers)));
            SessionManager.UserRoles.Clear();
        }

        /// <summary>
        /// Scenario: Test GetDocumentPreview method with special features.
        /// Expectation:Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetDocumentPreviewWithSpecialFeaturesTest()
        {
            //Arrange
            var request = new PreviewRequestViewModel
            {
                DocumentId = "8425624",
                DocumentIndex = 1,
                SearchType = "bs"
            };
            SessionManager.UserRoles = new List<string>() { UserRole.CompanyAdministrator, UserRole.LegalIntelligenceDeveloper };
            var expectedSpecialFeatures = new[] { SpecialFeatureLinkType.LawDelegated, SpecialFeatureLinkType.LawPolicy, SpecialFeatureLinkType.LawReference };
            var previewResponse = new PreviewResponse();
            previewResponse.SpecialFeatureLinks.AddRange(new List<SpecialFeatureLink>
            {
                new SpecialFeatureLink {Name = SpecialFeatureLinkType.LawDelegated, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Gedelegeerde regelgeving"},
                new SpecialFeatureLink {Name = SpecialFeatureLinkType.LawPolicy, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Beleidsregels"},
                new SpecialFeatureLink {Name = SpecialFeatureLinkType.LawReference, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Verwijzingen naar deze regeling"}
            });
            _mockDocumentPreviewServiceProxy.Expect(x => x.GetPreview(null)).Return(previewResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as PreviewViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.SpecialFeatureLinks);
            Assert.AreEqual(3, viewModel.SpecialFeatureLinks.Count);
            CollectionAssert.AreEqual(expectedSpecialFeatures, viewModel.SpecialFeatureLinks.Select(x => x.Name).ToArray());
            SessionManager.UserRoles.Clear();
        }

        /// <summary>
        /// Scenario: Test CopyDocumentInfo method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void CopyDocumentInfoTest()
        {
            //Arrange
            const string title = "2014-2015, - Agenda's Eerste en Tweede Kamer - Tweede Kamer - 26-09-2014";
            const string url = "documents/7208936";
            const string sourceUrl = "https://uitspraken.rechtspraak.nl/inziendocument?id=ECLI:NL:RBDHA:2017:2111";
            const string expectedDocUrl = "https://localhost/LIWeb/documents/7208936";

            //Act
            var actual = _target.CopyDocumentInfo(title, url, sourceUrl) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CopyDocumentInfoViewModel;
            Assert.IsNotNull(viewModel, "View model is null");
            Assert.AreEqual(title, viewModel.Title);
            Assert.AreEqual(expectedDocUrl, viewModel.Url);
            Assert.AreEqual(sourceUrl, viewModel.SourceUrl);
        }

        /// <summary>
        /// Scenario: Test the search result print view method.
        /// Expectation: Method should return view. 
        /// </summary>
        [TestMethod]
        public void PrintSearchResultTest()
        {
            //Act
            var actual = _target.PrintSearchResult() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test HasDateField method.
        /// Expectation: Method should return true. 
        /// </summary>
        [TestMethod]
        public void HasDateFieldTest()
        {
            //Arrange
            _mockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterQueryFields(null)).Return(new List<string> { "DatePublication:[2011-03-16T00:00:00.000Z TO 2015-04-04T00:00:00.000Z]", "IssueYear:" }).IgnoreArguments();
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.HasDateField(new List<int> { 1, 2 }, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test HasDateField method for only query.
        /// Expectation: Method should return true. 
        /// </summary>
        [TestMethod]
        public void HasDateFieldOnlyQueryTest()
        {
            //Arrange
            _mockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterQueryFields(null)).Return(new List<string> { "DatePublication:[2011-03-16T00:00:00.000Z TO 2015-04-04T00:00:00.000Z]" }).IgnoreArguments();
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.HasDateField(new List<int> { 1 }, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test HasDateField method for non date field filter.
        /// Expectation: Method should return false. 
        /// </summary>
        [TestMethod]
        public void HasDateFieldNotContainsDateFieldTest()
        {
            //Arrange
            _mockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterQueryFields(null)).Return(new List<string> { "Jurisdiction_HF:(\"1|010_Nederland|010_Rechtspraak\")" }).IgnoreArguments();
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.HasDateField(new List<int> { 1 }, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test HasDateField method with null customfilterIds.
        /// Expectation: Method should return false. 
        /// </summary>
        [TestMethod]
        public void HasDateFieldWithNullCustomFilterIdsTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.HasDateField(null, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test HasDateField method with search text.
        /// Expectation: Result should return true. 
        /// </summary>
        [TestMethod]
        public void HasDateFieldWithSearchTextTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            const string searchText = "2010";
            _mockProfileServiceProxy.Expect(x => x.GetAutoFilters(null)).Return(new List<string> { "DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]" }).IgnoreArguments();

            //Act
            var actual = _target.HasDateField(null, searchText);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test HasDateField method with search text and Non date field auto filter.
        /// Expectation: Result should return false. 
        /// </summary>
        [TestMethod]
        public void HasDateFieldWithSearchTextAndNonDateAutoFilterTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            const string searchText = "NJ";
            _mockProfileServiceProxy.Expect(x => x.GetAutoFilters(null)).Return(new List<string> { "Source:NJ" }).IgnoreArguments();

            //Act
            var actual = _target.HasDateField(null, searchText);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test IsValidDate method
        /// Expectation:Result should be true.
        /// </summary>
        [TestMethod]
        public void IsValidDateTest()
        {
            //Arrange
            const string date = "12-04-2016";
            const bool expected = true;

            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("IsValidDate", new object[] { date }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsValidDate method with null
        /// Expectation:Result should be false.
        /// </summary>
        [TestMethod]
        public void IsValidDateWithNullTest()
        {
            //Arrange
            const bool expected = false;

            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("IsValidDate", new object[] { null }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsValidDate method with invalid date format
        /// Expectation:Result should be false.
        /// </summary>
        [TestMethod]
        public void IsValidDateWithInvalidDateTest()
        {
            //Arrange
            const string date = "12/05/2016";
            const bool expected = false;

            //Act
            var pt = new PrivateType(typeof(SearchController));
            var actual = pt.InvokeStatic("IsValidDate", new object[] { date }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: User is in search results page and clicks on heir link from top.
        /// Expectation: User will redirect to comprehensive search page with applied filter
        /// </summary>
        [TestMethod]
        public void BackToComprehensiveSearchTest()
        {
            //Arrange
            var request = new ComprehensiveSearchViewModel
            {
                SearchText = "test",
                AuthorSearchText = "test",
                TitleSearchText = "test",
                IsBooleanWildcardSearch = true
            };
            request.AdvanceFilters.Add(new AdvanceFilterViewModel());
            request.AdvanceFilters.ElementAt(0).Filters.AddRange(new List<string> { "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak" });

            //Act
            var actual = _target.BackToComprehensiveSearch(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual("/search/comprehensive?q=test&q.title=test&q.author=test&q.bool=true", actual.GetObject<string>("response"));
            Assert.IsNotNull(_target.TempData[GeneralTempDataKeyName.AdvanceFilters]);
        }

        /// <summary>
        /// Scenario: User is in search results page and clicks on show all result link from group, then we need to keep all advance filter which current advance search have.
        /// Expectation: All advance filters should be kept in temp data.
        /// </summary>
        [TestMethod]
        public void SetAdvanceSearchFiltersTest()
        {
            //Arrange
            var publisherFilter = new AdvanceFilterViewModel();
            publisherFilter.Filters.Add("Publisher:SDU");
            var advanceSearchFilters = new List<AdvanceFilterViewModel> { publisherFilter };

            //Act
            var actual = _target.SetAdvanceSearchFilters(advanceSearchFilters) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
            Assert.IsNotNull(_target.TempData[GeneralTempDataKeyName.AdvanceFilters]);
        }

        /// <summary>
        /// Scenario: Test GetSearchProfile with null request
        /// Expectation: Actual output should be null
        /// </summary>
        [TestMethod]
        public void GetSearchProfileWithNullDataTest()
        {
            //Act
            var actual = _target.GetSearchProfile(null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ProfileResponseViewModel;
            Assert.IsNull(viewModel);
        }

        /// <summary>
        /// Scenario: Test GetSearchProfile with Valid data
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.SearchV2.Profile.AutoFilterInformation.set_Text(System.String)")]
        [TestMethod]
        public void GetSearchProfileWithValidDataTest()
        {
            //Arrange
            var searchProfileRequest = new ProfileRequest
            {
                SearchText = "recht"
            };
            var profileRequest = new ProfileRequestViewModel { SearchText = "NJ", Breadcrumb = "Alle resultaten > NJ", IsAdvanceSearch = true, NegativeSearchText = "recht", IsBooleanWildcardSearch = true };
            var profileData = new ProfileData();
            profileData.AutoFilters.AddRange(new List<AutoFilterInformation> { new AutoFilterInformation { Text = "NJ" } });
            profileData.OtherTerms.AddRange(new List<Term> { new Term { Value = "recht", Field = "word" }, new Term { Value = "12", Field = "NUMBER" }, new Term { Value = "2001", Field = "DD_YEAR" } });
            _mockProfileServiceProxy.Expect(x => x.GetProfileData(searchProfileRequest)).Return(profileData).IgnoreArguments();

            //Act
            var actual = _target.GetSearchProfile(profileRequest) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ProfileResponseViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("NJ", viewModel.SearchText);
            Assert.AreEqual("recht", viewModel.NegativeSearchText);
            Assert.AreEqual("Alle resultaten > NJ", viewModel.Breadcrumb);
            Assert.AreEqual(true, viewModel.IsAdvanceSearch);
            Assert.IsNotNull(viewModel.ProfileData);
            Assert.IsNotNull(viewModel.ProfileData.AutoFilters);
            Assert.AreEqual(1, viewModel.ProfileData.AutoFilters.Count);
            Assert.AreEqual("NJ", viewModel.ProfileData.AutoFilters.ElementAt(0).Text);
            Assert.IsNotNull(viewModel.ProfileData.OtherTerms);
            Assert.AreEqual(3, viewModel.ProfileData.OtherTerms.Count);
            Assert.AreEqual("word", viewModel.ProfileData.OtherTerms.ElementAt(0).Field);
            Assert.AreEqual("recht", viewModel.ProfileData.OtherTerms.ElementAt(0).Value);
            Assert.AreEqual("NUMBER", viewModel.ProfileData.OtherTerms.ElementAt(1).Field);
            Assert.AreEqual("12", viewModel.ProfileData.OtherTerms.ElementAt(1).Value);
            Assert.AreEqual("DD_YEAR", viewModel.ProfileData.OtherTerms.ElementAt(2).Field);
            Assert.AreEqual("2001", viewModel.ProfileData.OtherTerms.ElementAt(2).Value);
            Assert.AreEqual(true, viewModel.IsBooleanWildcardSearch);
        }

        /// <summary>
        /// Scenario: Test GetSearchProfile with excluded auto filter.
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void GetSearchProfileWithValidDataWithExcludedFilterTest()
        {
            //Arrange
            var profileRequest = new ProfileRequest
            {
                SearchText = "recht"
            };
            var profileRequestViewModel = new ProfileRequestViewModel { SearchText = "NJ", Breadcrumb = "Alle resultaten", IsAdvanceSearch = true, NegativeSearchText = "recht" };
            profileRequest.ExcludedFilters.Add("Sources:NJ");
            var profileData = new ProfileData();
            profileData.OtherTerms.AddRange(new List<Term> { new Term { Value = "recht", Field = "word" }, new Term { Value = "12", Field = "NUMBER" }, new Term { Value = "2001", Field = "DD_YEAR" } });
            _mockProfileServiceProxy.Expect(x => x.GetProfileData(profileRequest)).Return(profileData).IgnoreArguments();

            //Act
            var actual = _target.GetSearchProfile(profileRequestViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ProfileResponseViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("NJ", viewModel.SearchText);
            Assert.AreEqual("recht", viewModel.NegativeSearchText);
            Assert.AreEqual("Alle resultaten", viewModel.Breadcrumb);
            Assert.AreEqual(true, viewModel.IsAdvanceSearch);
            Assert.IsNotNull(viewModel.ProfileData);
            Assert.IsNotNull(viewModel.ProfileData.AutoFilters);
            Assert.AreEqual(0, viewModel.ProfileData.AutoFilters.Count);
            Assert.IsNotNull(viewModel.ProfileData.OtherTerms);
            Assert.AreEqual(3, viewModel.ProfileData.OtherTerms.Count);
            Assert.AreEqual("word", viewModel.ProfileData.OtherTerms.ElementAt(0).Field);
            Assert.AreEqual("recht", viewModel.ProfileData.OtherTerms.ElementAt(0).Value);
            Assert.AreEqual("NUMBER", viewModel.ProfileData.OtherTerms.ElementAt(1).Field);
            Assert.AreEqual("12", viewModel.ProfileData.OtherTerms.ElementAt(1).Value);
            Assert.AreEqual("DD_YEAR", viewModel.ProfileData.OtherTerms.ElementAt(2).Field);
            Assert.AreEqual("2001", viewModel.ProfileData.OtherTerms.ElementAt(2).Value);
            Assert.AreEqual(false, viewModel.IsBooleanWildcardSearch);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method for spellcheck suggestions
        /// Expectation: Result should be valid suggestions for searchtext.
        /// </summary>
        [TestMethod]
        public void SearchDocumentForSpellcheckSuggestionsTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "recht",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/LIWeb/search?q=recth *fiits* indaa"
            };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetSuggestions(null)).Return(new SpellcheckResult { DisplayText = "@START@rech@END@ *@START@faits@END@* @START@india@END@", ReplaceText = "rech *faits* india" }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("<strong>rech</strong> *<strong>faits</strong>* <strong>india</strong>", viewModel.SearchResponse.SpellSuggestion.DisplayText);
            Assert.AreEqual("rech *faits* india", viewModel.SearchResponse.SpellSuggestion.ReplaceText);
        }

        /// <summary>
        /// Scenario: Test Index method for edit alert
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForEditAlertTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Edit
            };
            var alertDetails = new AlertDetails
            {
                Name = "Test",
                Note = "This is test",
                SearchText = "recht",
                SortBy = "RELEVANCE_DESC",
                SearchType = "basic search"
            };
            alertDetails.FilterQueriesItem.AddRange(new List<string> { "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak", "PublicationYearGroup:2000-2009" });
            alertDetails.ExcludedFilterQueries.AddRange(new List<string> { "Jurisdiction_HF:1|011_Lokaal|000_Regelingen", "PublicationYearGroup:2010-2015" });
            _mockAlertServiceProxy.Expect(x => x.GetDetails(1, 1)).Return(alertDetails).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, viewModel.SearchRequest.Sort);
            Assert.AreEqual("Test", viewModel.SearchRequest.AlertDetail.Name);
            Assert.AreEqual("This is test", viewModel.SearchRequest.AlertDetail.Note);
            Assert.AreEqual("Eenvoudig", viewModel.SearchRequest.AlertDetail.SearchType);
            Assert.AreEqual(27, viewModel.NavigationLabels.Count);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            Assert.IsTrue(viewModel.SearchRequest.Filters.Count == 2);
            Assert.IsTrue(viewModel.SearchRequest.ExcludedFilters.Count == 2);
        }

        /// <summary>
        /// Scenario: Test Index method for edit alert when already navigation filters exists
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForEditAlertWithNavigationTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Edit,
                SearchType = "bs",
                Filters = new List<string> { "PublicationYearGroup:2000-2009" },
                ExcludedFilters = new List<string> { "PublicationYearGroup:2010-2015" }
            };
            var alertDetails = new AlertDetails
            {
                Name = "Test",
                Note = "This is test",
                SearchText = "recht",
                SortBy = "RELEVANCE_DESC",
                SearchType = "basic search"
            };
            alertDetails.FilterQueriesItem.AddRange(new List<string> { "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak", "PublicationYearGroup:2000-2009" });
            alertDetails.ExcludedFilterQueries.AddRange(new List<string> { "Jurisdiction_HF:1|011_Lokaal|000_Regelingen", "PublicationYearGroup:2010-2015" });
            _mockAlertServiceProxy.Expect(x => x.GetDetails(1, 1)).Return(alertDetails).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.SearchRequest.Filters.Count == 2);
            Assert.IsTrue(viewModel.SearchRequest.ExcludedFilters.Count == 2);
        }

        /// <summary>
        /// Scenario: Test Index method for edit alert with unauthorized access
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForEditAlertWithUnauthorizedAccessTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Edit,
                SearchType = "bs"
            };
            _mockAlertServiceProxy.Expect(x => x.GetDetails(1, 1)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method for execute alert
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentForAlertExecuteTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.Days,
                Days = 7
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = "basic search" };
            _mockTextSearchServiceProxy.Expect(x => x.ExecuteAlert(null)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual("Eenvoudig", viewModel.SearchResponse.AlertDetail.SearchType);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method for alert replay
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentForReplayAlertTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                ViewId = "971f5f5f-dfe9-4cda-b71a-1ba80e20c144"
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = "basic search" };
            _mockTextSearchServiceProxy.Expect(x => x.ReplayAlert(null)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual("Eenvoudig", viewModel.SearchResponse.AlertDetail.SearchType);
            Assert.AreEqual("bs", viewModel.SearchResponse.AlertDetail.ExecutionSearchType);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method for alert replay when no access
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentForReplayAlertWhenNoAccessTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                ViewId = "971f5f5f-dfe9-4cda-b71a-1ba80e20c144"
            };
            _mockTextSearchServiceProxy.Expect(x => x.ReplayAlert(null)).Return(new SearchResponse { Count = 0 }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(false, viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(0, viewModel.SearchResponse.Count);
            Assert.IsNull(viewModel.SearchResponse.AlertDetail);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method for alert replay when sub site changed
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentForReplayAlertWhenSubSiteChangedTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                ViewId = "971f5f5f-dfe9-4cda-b71a-1ba80e20c144",
                StartOffset = 0
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = "basic search", IsSiteChanged = true };
            _mockTextSearchServiceProxy.Expect(x => x.ReplayAlert(null)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual("Eenvoudig", viewModel.SearchResponse.AlertDetail.SearchType);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method for alert replay when alert criteria changed
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentForReplayAlertWhenAlertCriteriaChangedTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                ViewId = "971f5f5f-dfe9-4cda-b71a-1ba80e20c144"
            };
            var alertDetail = new AlertDetail { Name = "Test Alert", Note = "This is test alert", SearchText = "recht", SearchType = "basic search", IsAlertCriteriaChanged = true };
            _mockTextSearchServiceProxy.Expect(x => x.ReplayAlert(null)).Return(new SearchResponse { Count = 10, AlertDetail = alertDetail }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNotNull(viewModel.SearchResponse.AlertDetail);
            Assert.AreEqual("Test Alert", viewModel.SearchResponse.AlertDetail.Name);
            Assert.AreEqual("recht", viewModel.SearchResponse.AlertDetail.SearchText);
            Assert.AreEqual("Eenvoudig", viewModel.SearchResponse.AlertDetail.SearchType);
        }

        /// <summary>
        /// Scenario: When user search the document and get the latest visited document with invalid parameters
        /// Expectation: Result should not be null and returns false as success
        /// </summary>
        [TestMethod]
        public void GetVisitedDocumentsFailedTest()
        {
            //Act
            var actual = _target.GetVisitedDocuments(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user search the document request for documents link
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentOptionFailedTest()
        {
            //Act
            var actual = _target.GetDocumentOption(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user search the document request for documents options
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentOptionTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            _mockDocumentOptionServiceProxy.Expect(x => x.GetDocumentOption(null)).Return(GetDocumentOptionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentOption(GetDocumentOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreNotEqual(false, actual.Data);
            var resultDocuments = (DocumentOptionResponse)actual.Data;
            Assert.AreEqual(6, resultDocuments.DocumentOptionResponseMetadata.Count);
            Assert.AreEqual("19387950", resultDocuments.DocumentOptionResponseMetadata.Where(s => !s.ShowInOriginalSource).Select(s => s.DocumentId).FirstOrDefault());
            Assert.AreEqual(true, string.Equals("Aansprakelijkheid in belastingzaken", resultDocuments.DocumentOptionResponseMetadata.Where(s => s.ShowInOriginalSource).Select(s => s.Source).FirstOrDefault()));
        }

        /// <summary>
        /// Scenario: When user search the document
        /// Expectation: Result should not be null and returns true as success with list of documents
        /// </summary>
        [TestMethod]
        public void GetVisitedDocumentsSuccessTest()
        {
            //Arrange
            var documents = new List<string> { "118756", "118766", "118776", "118790" };
            var visitedDocuments = new List<string> { "118756", "118766" };
            _mocDocumentVisitedServiceProxy.Expect(x => x.GetVisitedDocuments(null)).Return(visitedDocuments).IgnoreArguments();

            //Act
            var actual = _target.GetVisitedDocuments(documents);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var docs = (List<string>)actual.Data;
            Assert.AreEqual(visitedDocuments.Count, docs.Count);
            Assert.AreEqual(visitedDocuments[0], docs[0]);
            Assert.AreEqual(visitedDocuments[1], docs[1]);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method with change in serach parameters from alert.
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithChangeSearchParametersFromAlertTest1()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                AlertId = 1,
                SearchText = "recht",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.ComprehensiveSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/LIWeb/search?q=recht",
                AdvanceSearch = new AdvanceSearchViewModel
                {
                    TitleSearchText = "recht",
                    DateFilterField = "DateAdded",
                    DateFilterEndValue = "23-11-2016"
                }
            };
            request.AdvanceSearch.AdvanceFilters.AddRange(new List<AdvanceFilterViewModel> { new AdvanceFilterViewModel() });
            request.AdvanceSearch.AdvanceFilters.ElementAt(0).Filters.Add("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak$$1|015_Europa|000_Internationaal");
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
        }

        /// <summary>
        /// Scenario: Test Index method for execute alert
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IndexForExecuteAlertTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.All
            };
            var executeAlertDetails = new AlertDetails
            {
                SortBy = "RELEVANCE_DESC",
                SearchType = "basic search"
            };

            _mockAlertServiceProxy.Expect(x => x.GetAlertDetails(1, 1)).Return(executeAlertDetails).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, viewModel.SearchRequest.Sort);
            Assert.AreEqual(27, viewModel.NavigationLabels.Count);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsTrue(viewModel.SearchRequest.Filters.Count == 0);
            Assert.IsTrue(viewModel.SearchRequest.ExcludedFilters.Count == 0);
        }

        /// <summary>
        /// Scenario: When user open the document preview from the dossier search result page.
        /// Expectation: Result should not be null and returns the expected values.
        /// </summary>
        [TestMethod]
        public void GetDocumentPreviewFromDossierTest()
        {
            //Arrange
            var request = new PreviewRequestViewModel
            {
                DocumentId = "789745",
                DocumentIndex = 5,
                SearchType = "Recht",
                DossierId = 4245
            };
            SessionManager.UserRoles = new List<string>() { UserRole.CompanyAdministrator };
            var previewResponse = new PreviewResponse
            {
                Title = "Recht Op",
                Summary = "NTER n nummer 9 n september 2007174 HERZIENING EU-VERDRAGEN Besluiten EU De Europese Recht is dood – leve de Europese Recht Mr. R. Barents T ijdens de vergadering van de Europese Raad van 21 en 22 juni 2007 is door de 27 lidstaten overeen- stemming bereikt over de elementen van een nieuw verdrag dat in de plaats moet komen van de Europese Grondwet. De ratificatie van de Grondwet vormde, na de negatief uitgevallen referenda in Frankrijk en Nederland, geen haalbare optie meer. De ratificatie van de Grondwet vormde, na de negatief uitgevallen referenda in Frankrijk en Nederland, geen haalbare optie meer",
                WithoutFallbackUrl = "documents/789745?srcfrm=basic+search&fb=0",
                WithoutHighlightingUrl = "documents/789745?hl=0",
                PermalinkUrl = "documents/789745",
                IsLawBrowserDocument = true,
                Metadata = new List<PreviewMetadata>
                {
                    new PreviewMetadata
                    {
                        Key = "Juridiction",
                        Label = "Jurisdictie",
                        Value = "Nederland"
                    }
                },
                RelatedDossiers = new List<RelatedDossier>
                {
                    new RelatedDossier
                    {
                        Id = 223,
                        Name = "Test1"
                    }
                },
                Tags = new List<string>
                {
                    "Dossier document tag 1",
                    "Dossier document tag 2"
                }
            };
            previewResponse.Snippets.AddRange(new List<string>
            {
                                    "GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.",
                                    "deze wijze worden gepubliceerd. BESTUUR & <em>RECHT</em> . Gemeenteblad. Overige overheidsinformatie . Websites. Overheid.nl - Lagere overheden . Gmb. 2018, 86382 . Gemeenteblad. Overige overheidsinformatie . Bestuur (Organisatie en beleid) . BESTUUR & <em>RECHT</em>."
                                });
            _mockDocumentPreviewServiceProxy.Expect(x => x.GetPreview(null)).Return(previewResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as PreviewViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(previewResponse.Title, viewModel.Title);
            Assert.AreEqual("NTER n nummer 9 n september 2007174 HERZIENING EU-VERDRAGEN Besluiten EU De Europese Recht is dood – leve de Europese Recht Mr. R. Barents T ijdens de vergadering van de Europese Raad van 21 en 22 juni 2007 is door de 27 lidstaten overeen- stemming bereikt over de elementen van een nieuw verdrag dat in de plaats moet komen van de Europese Grondwet. De ratificatie van de Grondwet vormde, na de negatief uitgevallen referenda in Frankrijk en Nederland, geen haalbare optie meer. De ratificatie van d[...]", viewModel.Summary);
            Assert.AreEqual("NTER n nummer 9 n september 2007174 HERZIENING EU-VERDRAGEN Besluiten EU De Europese Recht is dood – leve de Europese Recht Mr. R. Barents T ijdens de vergadering van de Europese Raad van 21 en 22 jun[...]", viewModel.TruncatedSummary);
            Assert.AreEqual(true, viewModel.IsDisplayMoreSummaryLink);
            Assert.AreEqual(previewResponse.RelatedDossiers.Count, viewModel.RelatedDossiers.Count);
            Assert.AreEqual(false, viewModel.IsDisplayMoreDossierLink);
            Assert.AreEqual(previewResponse.IsLawBrowserDocument, viewModel.IsLawBrowserDocument);
            Assert.AreEqual(previewResponse.PermalinkUrl, viewModel.PermalinkUrl);
            Assert.AreEqual(previewResponse.WithoutFallbackUrl, viewModel.WithoutFallbackUrl);
            Assert.AreEqual(previewResponse.Snippets.Count, viewModel.Snippets.Count);
            Assert.AreEqual("documents/789745?hl=0", viewModel.WithoutHighlightingUrl);
            Assert.IsNotNull(viewModel.Tags);
            Assert.AreEqual(previewResponse.Tags.Count, viewModel.Tags.Count);
        }

        /// <summary>
        /// Scenario: When requested to get interesting term with null parameter.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetInterestingTermWithNullRequestTest()
        {
            //Act
            var actual = _target.GetInterestingTerm(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When requested to get interesting term of document.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetInterestingTermTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new InterestingTermViewModel { DocumentId = "10000001" };
            var expectedDocumentId = request.DocumentId;
            const int expectedInterestingTermCount = 8;
            _mockTermSuggestionServiceProxy.Expect(x => x.GetInterestingTerm(null)).IgnoreArguments().Return(InterestingTermResponse);

            //Act
            var actual = _target.GetInterestingTerm(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var actualResponse = (InterestingTermResponse)actual.Data;
            Assert.AreEqual(expectedDocumentId, actualResponse.DocumentId);
            Assert.AreEqual(expectedInterestingTermCount, actualResponse.Terms.Count);
            Assert.AreEqual(InterestingTerm.First(), actualResponse.Terms.First());
            Assert.AreEqual(InterestingTerm.Last(), actualResponse.Terms.Last());
        }

        /// <summary>
        /// Scenario: Test SearchDocument when solr exception
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "queryparser"), SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "lucene"), SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "ParseException")]
        [TestMethod]
        public void SearchDocumentWhenSolrExceptionTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "in dienst * treden",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/LIWeb/search?q=%22in%20dienst%20*%20treden%22%20"
            };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Throw(new HttpException("org.apache.lucene.queryparser.classic.ParseException")).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKeys(null)).Return(new Dictionary<string, string>
            {
                {ContentKey.SolrSearchParseErrorMessage, "This may be possible because the entered search text has an incorrect format. Try again with updated search text. "}
            }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(false, viewModel.IsSuccess);
            Assert.IsTrue(viewModel.ErrorMessage.IndexOf("incorrect format", StringComparison.Ordinal) > -1);
            Assert.IsNull(viewModel.SearchResponse);
        }

        /// <summary>
        /// Scenario: Test LoadBookmarks with null request
        /// Expectation: Actual output should be null
        /// </summary>
        [TestMethod]
        public void LoadBookmarksWithNullRequestTest()
        {
            //Act
            var actual = _target.LoadBookmarks(null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentBookmarksViewModel;
            Assert.IsNull(viewModel);
        }

        /// <summary>
        /// Scenario: Test LoadBookmarks with bookmark data
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void LoadBookmarksWithBookmarkDataTest()
        {
            //Arrange
            var source = "Huurrechtmemo 2018/2019 - druk: 1 - 2018";
            _mockDocumentBookmarkServiceProxy.Expect(x => x.GetDocumentBookmarks(1, "21761256")).Return(DocumentBookmarks).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadBookmarks(source) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DocumentBookmarksViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("Huurrechtmemo 2018/2019 - druk: 1 - 2018", viewModel.Source);
            Assert.IsNotNull(viewModel.Bookmarks);
            Assert.AreEqual(2, viewModel.Bookmarks.Count);
            Assert.AreEqual("INHOUDSOPGAVE", viewModel.Bookmarks.ElementAt(0).Name);
            Assert.AreEqual(10, viewModel.Bookmarks.ElementAt(0).PageNumber);
            Assert.AreEqual("Pagina 12", viewModel.Bookmarks.ElementAt(1).Name);
            Assert.AreEqual(12, viewModel.Bookmarks.ElementAt(1).PageNumber);
        }

        /// <summary>
        /// Scenario: When requested to delete bookmarks.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteBookmarkWithNullRequestTest()
        {
            //Act
            var actual = _target.DeleteBookmark(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When requested to delete bookmarks.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteBookmarkWithRequest()
        {
            //Arrange
            _mockDocumentBookmarkServiceProxy.Expect(x => x.Delete(new RemoveDocumentBookmark())).IgnoreArguments();

            //Act
            var actual = _target.DeleteBookmark(297);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ICollection<DocumentBookmarkViewModel>;
            Assert.IsNull(model);
        }

        /// <summary>  
        /// Scenario: Test SearchDocument method when user search law for specific date
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithVersionLinkSpecialFeatureTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "aw 19-3-2019",
                StartOffset = 0,
                SearchType = WebConstants.SearchType.BasicSearch,
                Sort = TextSearchSortOrder.RelevanceDesc,
                CurrentUrl = "https://localhost/liweb/search?q=%20aw%2019-3-2019&sort=RELEVANCE_DESC",
            };
            var response = new SearchResponse { Count = 1 };
            response.Documents.Add(GetDocument());
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(response).IgnoreArguments();
            const string expectedVersionLinkUrl = "https://wetten.overheid.nl/BWBR0001886/geldigheidsdatum_19-03-2019";
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(1, viewModel.SearchResponse.Count);
            Assert.AreEqual(1, viewModel.SearchResponse.Documents.Count);
            var documentSpecialFeatures = viewModel.SearchResponse.Documents.First().SpecialFeatureLinks;
            Assert.IsTrue(documentSpecialFeatures.HasItem());
            Assert.AreEqual(1, documentSpecialFeatures.Count);
            Assert.AreEqual(SpecialFeatureLinkType.NederlandVersionLink, documentSpecialFeatures.FirstOrDefault()?.Name);
            Assert.AreEqual(expectedVersionLinkUrl, documentSpecialFeatures.FirstOrDefault()?.Url);
        }

        /// <summary>
        /// Scenario: "SearchDocuments" Method for send requestid as uuid to pass in solr query, also get same requestid in response.
        /// Expectation:Result should not be null and get result with requestid as uuid.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithRequestIdTest()
        {
            //Arrange
            const string expectedRequestId = "d21d4e50-82bc-4a70-8222-c304aa25a984";
            var request = new SearchRequestViewModel
            {
                SearchText = "bw",
                SearchType = WebConstants.SearchType.BasicSearch
            };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 20, SearchRequestId = "d21d4e50-82bc-4a70-8222-c304aa25a984" }).IgnoreArguments();
            _mockTextSearchServiceProxy.Expect(x => x.GetJelDictionaries(115416)).Return(new List<string> { "jel_ennl", "jel_nlde", "jel_denl" }).IgnoreArguments();

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.IsSuccess);
            Assert.AreEqual(expectedRequestId, viewModel.SearchResponse.SearchRequestId);
            Assert.AreEqual(20, viewModel.SearchResponse.Count);
        }

        /// <summary>
        /// Scenario: Test Method for Gets the parliament summary as per document id.
        /// Expectation: Result should not be null and returns should be ParliamentSummaryResponse with parliament summary. 
        /// </summary>
        [TestMethod]
        public void GetParliamentSummaryTest()
        {
            //Arrange
            _mockSpecialFeatureSearchServiceProxy.Expect(x => x.GetParliamentSummary(null)).Return(ParliamentSummaryResponse).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.GetParliamentSummary("20672537") as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ParliamentSummaryViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(ParliamentSummaryResponse.DocumentTitle, viewModel.SummaryResponse.DocumentTitle);
            Assert.AreEqual(ParliamentSummaryResponse.IssuingInstitution, viewModel.SummaryResponse.IssuingInstitution);
            Assert.AreEqual(ParliamentSummaryResponse.LawId, viewModel.SummaryResponse.LawId);
            Assert.AreEqual(ParliamentSummaryResponse.Synonyms, viewModel.SummaryResponse.Synonyms);
        }

        /// <summary>
        /// Scenario: Test Index method for user not eligible for Nps feedback campaign.
        /// Expectation: Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IndexForUserNotEligibleForNpsFeedbackCampaignTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht<"
            };
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleForNpsFeedbackCampaign(TestUserData.UserId)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.IsTrue(SessionManager.IsEligibleForNpsFeedbackCampaign.HasValue);
            Assert.IsFalse(SessionManager.IsEligibleForNpsFeedbackCampaign.Value);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test Index method for user eligible for Nps feedback campaign.
        /// Expectation: Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IndexForUserEligibleForNpsFeedbackCampaignTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht<"
            };
            SessionManager.UserId = 1;
            SessionManager.CompanyId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleForNpsFeedbackCampaign(TestUserData.UserId)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.IsTrue(SessionManager.IsEligibleForNpsFeedbackCampaign.HasValue);
            Assert.IsTrue(SessionManager.IsEligibleForNpsFeedbackCampaign.Value);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method when request is null.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeaturesWithNullRequestTest()
        {
            //Act
            var actual = _target.GetSpecialFeatures(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when request does not have document identifiers.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeaturesWithoutDocumentIdentifiersInRequestTest()
        {
            //Arrange
            var documentIds = new List<string>();

            //Act
            var actual = _target.GetSpecialFeatures(documentIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when request have invalid document identifiers.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeaturesWithInvalidDocumentIdentifiersInRequestTest()
        {
            //Arrange
            var documentIds = new List<string> { "" };

            //Act
            var actual = _target.GetSpecialFeatures(documentIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method when request does not have document identifiers.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeaturesTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var documentIds = new[] { "2001", "2002" };
            _mockSpecialFeatureSearchServiceProxy.Expect(x => x.GetSpecialFeatures(null)).Return(DocumentSpecialFeature).IgnoreArguments();

            //Act
            var actual = _target.GetSpecialFeatures(documentIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreNotEqual(false, actual.Data);
            var resultDocuments = (ICollection<DocumentSpecialFeature>)actual.Data;
            Assert.IsNotNull(resultDocuments);
            Assert.IsTrue(resultDocuments.HasItem());
            Assert.AreEqual(1, resultDocuments.Count);
            var firstDocumentOptions = resultDocuments.FirstOrDefault();
            Assert.IsNotNull(firstDocumentOptions);
            Assert.AreEqual(2, firstDocumentOptions.SpecialFeatures.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying a case when no snippets are available.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetDocumentSnippetsNoDataTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var documentIds = new List<string>();

            //Act
            var actual = _target.GetDocumentSnippets(documentIds, "recht", false, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method is verifying a case when no snippets are available.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetDocumentSnippetsInvalidDataTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var documentIds = new List<string> { "" };

            //Act
            var actual = _target.GetDocumentSnippets(documentIds, "recht", false, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method is verifying retrieval of document snippets.
        /// Expectation: Expected result should have contain document snippets.
        /// </summary>
        [TestMethod]
        public void GetDocumentSnippetsTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var documentIds = new[] { "4587954", "4587955" };
            var excludedFilters = new List<string> { "Sources:De\\ auto,\\ zakelijk\\ en\\ privé" };
            _mockTextSearchServiceProxy.Expect(x => x.GetDocumentSnippets(null)).Return(Snippets).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentSnippets(documentIds, "recht", false, excludedFilters);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var documentSnippets = (ICollection<DocumentSnippet>)actual.Data;
            Assert.IsNotNull(documentSnippets);
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, documentSnippets.Count);
            Assert.AreEqual(2, documentSnippets.ElementAt(0).Snippets.Count);
            Assert.AreEqual(2, documentSnippets.ElementAt(1).Snippets.Count);
            Assert.AreEqual("4587954", documentSnippets.ElementAt(0).DocumentId);
            Assert.AreEqual("4587955", documentSnippets.ElementAt(1).DocumentId);
        }

        /// <summary>
        /// Scenario: This test method is verifying save multi-view option preferences.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SaveMultiviewSelectionPreferenceTest()
        {
            //Arrange
            _mockUserPreferencesServiceProxy.Expect(x => x.SaveMultiviewOptionPreference(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveMultiviewSelectionPreference(MultiviewType.Large) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for testing Get the search text suggestions method.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetSearchTextSuggestionsTest()
        {
            //Arrange
            const string searchText = "Test";
            const int userId = 34567;
            var meanings = new List<string> { "auto", "vehicle" };
            var detail = new JelDictionary { Dictionary = "NLEN" };
            detail.Meanings.AddRange(meanings);
            var data = new List<JelResult>
            {
                new JelResult
                {
                    Term = "auto",
                    Dictionaries = { detail }
                }
            };
            var response = new JelTextSearchSuggestionResponse();
            response.JelResult.AddRange(data);

            _mockTextSearchServiceProxy.Expect(x => x.GetSearchTextSuggestions(searchText, userId)).Return(response).IgnoreArguments();
            //Act
            var actual = _target.GetSearchTextSuggestions(searchText);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for testing Get the search text suggestions method for null search text. 
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetSearchTextSuggestionsTestForNullSearchText()
        {
            //Arrange
            var data = new List<JelResult>
            {
                new JelResult
                {
                    Term = "auto"
                }
            };
            var response = new JelTextSearchSuggestionResponse();
            response.JelResult.AddRange(data);

            _mockTextSearchServiceProxy.Expect(x => x.GetSearchTextSuggestions(null, 0)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.GetSearchTextSuggestions(null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for testing Get the search text suggestions method for null results. 
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetSearchTextSuggestionsTestForNullResult()
        {
            //Arrange
            const string searchText = "Test";
            const int userId = 34567;

            _mockTextSearchServiceProxy.Expect(x => x.GetSearchTextSuggestions(searchText, userId)).Return(new JelTextSearchSuggestionResponse()).IgnoreArguments();

            //Act
            var actual = _target.GetSearchTextSuggestions(searchText);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test OpenTransactionInformation method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void OpenTransactionInformationTest()
        {
            //Arrange
            var transactions = new List<TransactionInformation>
            {
                new TransactionInformation{TransactionType = SearchTransactionType.DocumentParsing, ParentTransactionType = SearchTransactionType.TotalSearch, Duration = 1234, Level = 1}
            };

            //Act
            var actual = _target.OpenTransactionInformation(transactions) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ICollection<TransactionInformation>;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(1, viewModel.Count);
        }

        /// <summary>
        /// Scenario: Test method When requested to save search nps feedback.
        /// Expectation: Result should not be null.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveSearchNpsFeedbackRequestTest()
        {
            //Arrange
            var trackingId = Guid.NewGuid().ToString();
            var request = new NpsFeedbackViewModel
            {
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 5,
                TriggeredFrom = NpsTriggerType.Search,
                TrackingId = trackingId,
                UsageCriteriaTriggeredPoint = UsageCriteriaTriggeredPoint.SearchWithFilter
            };
            request.SurveyDrivers.AddRange(NpsFeedbackCampaignDriverData);
            _mockNpsFeedbackCampaignManager.Expect(x => x.SaveFeedbackCampaign(new NpsFeedbackRequest())).IgnoreArguments();

            //Act
            var actual = _target.SaveNpsFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method When requested to save alert nps feedback.
        /// Expectation: Result should not be null.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveAlertNpsFeedbackRequestTest()
        {
            //Arrange
            var trackingId = Guid.NewGuid().ToString();
            var request = new NpsFeedbackViewModel
            {
                Url = "https://localhost/liweb/awareness",
                Score = 9,
                TriggeredFrom = NpsTriggerType.Alert,
                TrackingId = trackingId,
                UsageCriteriaTriggeredPoint = null,
                IsTriggeredManually = true,
                IsNpsStored = true
            };
            request.SurveyDrivers.AddRange(NpsFeedbackCampaignDriverData);
            _mockNpsFeedbackCampaignManager.Expect(x => x.SaveFeedbackCampaign(new NpsFeedbackRequest())).IgnoreArguments();

            //Act
            var actual = _target.SaveNpsFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method When requested to save dossier nps feedback.
        /// Expectation: Result should not be null.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveDossierNpsFeedbackRequestTest()
        {
            //Arrange
            var trackingId = Guid.NewGuid().ToString();
            var request = new NpsFeedbackViewModel
            {
                Url = "https://localhost/liweb/dossiers",
                Score = 10,
                TriggeredFrom = NpsTriggerType.Dossier,
                TrackingId = trackingId,
                UsageCriteriaTriggeredPoint = null
            };
            request.SurveyDrivers.AddRange(NpsFeedbackCampaignDriverData);
            _mockNpsFeedbackCampaignManager.Expect(x => x.SaveFeedbackCampaign(new NpsFeedbackRequest())).IgnoreArguments();

            //Act
            var actual = _target.SaveNpsFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method When requested to save source nps feedback.
        /// Expectation: Result should not be null.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveSourceNpsFeedbackRequestTest()
        {
            //Arrange
            var trackingId = Guid.NewGuid().ToString();
            var request = new NpsFeedbackViewModel
            {
                Url = "https://localhost/liweb/sources?fq=Source_HF%3A0%7C450_Overheidspublicaties&fq=LawArea%3AAlgemeen",
                Score = 10,
                TriggeredFrom = NpsTriggerType.Source,
                TrackingId = trackingId,
                UsageCriteriaTriggeredPoint = null
            };
            request.SurveyDrivers.AddRange(NpsFeedbackCampaignDriverData);
            _mockNpsFeedbackCampaignManager.Expect(x => x.SaveFeedbackCampaign(new NpsFeedbackRequest())).IgnoreArguments();

            //Act
            var actual = _target.SaveNpsFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method When requested to save nps feedback when nps data is not be stored in database.
        /// Expectation: Result should not be null.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveNpsFeedbackRequestWhenNpsNotStoredTest()
        {
            //Arrange
            var trackingId = Guid.NewGuid().ToString();
            var npsFeedbackViewModel = new NpsFeedbackViewModel
            {
                Url = "https://localhost/liweb/sources?fq=Source_HF%3A0%7C450_Overheidspublicaties&fq=LawArea%3AAlgemeen",
                Score = 10,
                TriggeredFrom = NpsTriggerType.Source,
                TrackingId = trackingId,
                UsageCriteriaTriggeredPoint = null,
                IsTriggeredManually = true,
                IsNpsStored = false
            };

            //Act
            var actual = _target.SaveNpsFeedback(npsFeedbackViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test library catalog book code search.
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithLibraryCatalogBookCodeSearchTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "B001",
                SearchBy = SearchByOption.BookCode,
                StartOffset = 0,
                SearchType = WebConstants.SearchType.LibraryCatalog,
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            var actualSearchText = string.Empty;
            SessionManager.UserRoles = new List<string> { UserRole.LibraryCatalogAdministrator };
            var isLibraryCatalogSearch = false;
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(GetCatalogSearchWithBookCodeSearchResponse()).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                isLibraryCatalogSearch = searchRequest.SearchOption.IsLibraryCatalogSearch;
                actualSearchText = searchRequest.SearchText;
                return true;
            }));
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalogDocumentIds(null, 0)).IgnoreArguments().Return(new List<string> { "1149205", "1149206" });

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsTrue(isLibraryCatalogSearch);
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(1, viewModel.SearchResponse.Count);
            Assert.IsTrue(viewModel.SearchResponse.Documents.Select(x => x.ResultDocumentType).All(x => string.Equals(ResultDocumentType.Catalog, x, StringComparison.OrdinalIgnoreCase)));
            Assert.IsTrue(string.IsNullOrWhiteSpace(actualSearchText));
        }

        /// <summary>
        /// Scenario: Test library catalog book code search with invalid book code.
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithLibraryCatalogWithInvalidBookCodeSearchTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "B001",
                SearchBy = SearchByOption.BookCode,
                StartOffset = 0,
                SearchType = WebConstants.SearchType.LibraryCatalog,
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            SessionManager.UserRoles = new List<string> { UserRole.LibraryCatalogAdministrator };
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalogDocumentIds(null, 0)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsFalse(viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.IsNull(viewModel.SearchResponse);
        }

        /// <summary>
        /// Scenario:Test method for loading the jel text suggestions in the lightBox
        /// Expectation: Returns the partial view
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void LoadJelTextSuggestionsTest()
        {
            //Arrange
            const string searchText = "Wet prejudiciële vragen aan de Hoge Raad - Artikel II";

            // Act
            var actual = _target.LoadJelTextSuggestions(searchText) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as JelTextSearchSuggestionViewModel;
            Assert.IsNotNull(viewModel, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test library catalog borrower search.
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithLibraryCatalogBorrowerSearchTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "test user",
                SearchBy = SearchByOption.Borrower,
                StartOffset = 0,
                SearchType = WebConstants.SearchType.LibraryCatalog,
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            SessionManager.UserRoles = new List<string> { UserRole.LibraryCatalogAdministrator };
            var actualSearchText = string.Empty;
            var isLibraryCatalogSearch = false;
            var isLibraryCatalogBorrowerSearch = false;
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(GetLibraryCatalogSearchResponse()).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                isLibraryCatalogSearch = searchRequest.SearchOption.IsLibraryCatalogSearch;
                actualSearchText = searchRequest.SearchText;
                isLibraryCatalogBorrowerSearch = searchRequest.SearchOption.IsLibraryCatalogBorrowerSearch;
                return true;
            }));

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(2, viewModel.SearchResponse.Count);
            Assert.IsTrue(viewModel.SearchResponse.Documents.Select(x => x.ResultDocumentType).All(x => string.Equals(ResultDocumentType.Catalog, x, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual("test user", actualSearchText);
            Assert.IsTrue(isLibraryCatalogSearch);
            Assert.IsTrue(isLibraryCatalogBorrowerSearch);
        }

        /// <summary>
        /// Scenario: Test GetLawConversionTable Method.
        /// Expectation: Result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetLawConversionTableTest()
        {
            //Arrange
            var documentId = "20672537";
            _mockSpecialFeatureSearchServiceProxy.Expect(x => x.GetLawConversionTable(null)).Return(LawConversionTableResponse).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.GetLawConversionTable(documentId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LawConversionTableViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.Response);
            Assert.AreEqual(LawConversionTableResponse.LawConversionText, viewModel.Response.LawConversionText);
            Assert.AreEqual(1, viewModel.Response.LawConversions.Count);
            Assert.IsTrue(viewModel.ShowNavigatorLink);
        }

        /// <summary>
        /// Scenario: Test method When requested to save search nps feedback with usage criteria triggered points of search without filter.
        /// Expectation: Result should not be null.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveSearchNpsFeedbackRequestWithUsageCriteriaTriggeredPointsOfSearchWithoutFilterTest()
        {
            //Arrange
            var request = new NpsFeedbackViewModel
            {
                Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC",
                Score = 5,
                TriggeredFrom = NpsTriggerType.Search,
                TrackingId = Guid.NewGuid().ToString(),
                UsageCriteriaTriggeredPoint = UsageCriteriaTriggeredPoint.SearchWithoutFilter
            };
            request.SurveyDrivers.AddRange(NpsFeedbackCampaignDriverData);
            _mockNpsFeedbackCampaignManager.Expect(x => x.SaveFeedbackCampaign(new NpsFeedbackRequest())).IgnoreArguments();

            //Act
            var actual = _target.SaveNpsFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method with invalid request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetDecafInformationWhenInvalidRequestTest()
        {
            //Act
            var actual = _target.GetDecafInformation(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var actualDecafMetadata = actual.Data as DecafResponse;
            Assert.IsNotNull(actualDecafMetadata);
            Assert.IsFalse(actualDecafMetadata.IsAccessible);
            Assert.IsTrue(actualDecafMetadata.DecafInformation.Count == 0);
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method.
        /// Expectation: Expected result should have decaf information.
        /// </summary>
        [TestMethod]
        public void GetDecafInformationTest()
        {
            //Arrange
            var documentIds = new List<string>(new List<string> { "345566", "345587" });
            SessionManager.UserId = 1;
            _mockDecafInformationServiceProxy.Expect(x => x.GetDecafInformation(null)).Return(DecafInformation).IgnoreArguments();

            //Act
            var actual = _target.GetDecafInformation(documentIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var decafInformation = (DecafResponse)actual.Data;
            Assert.IsNotNull(decafInformation);
            Assert.IsNotNull(actual);
            Assert.AreEqual(DecafInformation.DecafMetadata.Count, decafInformation.DecafInformation.Count);
            Assert.AreEqual(6, decafInformation.DecafInformation.ElementAt(0).DecafMetadata.Count);
            Assert.AreEqual(1, decafInformation.DecafInformation.ElementAt(0).DecafMetadata.ElementAt(1).DecafDetail.Count);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).Claims.ElementAt(0).Label, decafInformation.DecafInformation.ElementAt(0).DecafMetadata.ElementAt(0).Label);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).Claims.ElementAt(1).DecafDetails.ElementAt(0).Label, decafInformation.DecafInformation.ElementAt(0).DecafMetadata.ElementAt(1).DecafDetail.ElementAt(0).Label);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).Claims.ElementAt(2).DecafDetails.ElementAt(0).Outcome, decafInformation.DecafInformation.ElementAt(0).DecafMetadata.ElementAt(2).DecafDetail.ElementAt(0).Outcome);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).Particularities.ElementAt(0).Outcome, decafInformation.DecafInformation.ElementAt(0).DecafMetadata.ElementAt(5).Outcome);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).Particularities.ElementAt(0).Label, decafInformation.DecafInformation.ElementAt(0).DecafMetadata.ElementAt(5).Label);
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method for empty response.
        /// Expectation: Expected result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDecafInformationForEmptyResponseTest()
        {
            //Arrange
            var documentIds = new List<string>(new List<string> { "345566", "345587" });
            SessionManager.UserId = 1;
            _mockDecafInformationServiceProxy.Expect(x => x.GetDecafInformation(null)).Return(new LI.Model.BusinessModel.Documents.DecafInformation { IsAccessible = true }).IgnoreArguments();

            //Act
            var actual = _target.GetDecafInformation(documentIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var actualDecafMetadata = actual.Data as DecafResponse;
            Assert.IsNotNull(actualDecafMetadata);
            Assert.IsTrue(actualDecafMetadata.IsAccessible);
            Assert.IsTrue(actualDecafMetadata.DecafInformation.Count == 0);
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method when user doesn't have access of any case essence source.
        /// Expectation: Expected result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDecafInformationWhenNoAccessOfCaseEssenceTest()
        {
            //Arrange
            var documentIds = new List<string>(new List<string> { "345566", "345587" });
            SessionManager.UserId = 1;
            _mockDecafInformationServiceProxy.Expect(x => x.GetDecafInformation(null)).Return(new LI.Model.BusinessModel.Documents.DecafInformation { IsAccessible = false }).IgnoreArguments();

            //Act
            var actual = _target.GetDecafInformation(documentIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var actualDecafMetadata = actual.Data as DecafResponse;
            Assert.IsNotNull(actualDecafMetadata);
            Assert.IsFalse(actualDecafMetadata.IsAccessible);
            Assert.IsTrue(actualDecafMetadata.DecafInformation.Count == 0);
        }

        /// <summary>
        /// Scenario: Test library catalog title search.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithLibraryCatalogTitleSearchTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "catalog",
                SearchBy = SearchByOption.Title,
                StartOffset = 0,
                SearchType = WebConstants.SearchType.LibraryCatalog,
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            SessionManager.UserRoles = new List<string> { UserRole.LibraryCatalogAdministrator };
            var actualSearchText = string.Empty;
            var isLibraryCatalogSearch = false;
            var isLibraryCatalogTitleSearch = false;
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(GetLibraryCatalogSearchResponse()).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                isLibraryCatalogSearch = searchRequest.SearchOption.IsLibraryCatalogSearch;
                actualSearchText = searchRequest.SearchText;
                isLibraryCatalogTitleSearch = searchRequest.SearchOption.IsTitleSearch;
                return true;
            }));

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(2, viewModel.SearchResponse.Count);
            Assert.IsTrue(viewModel.SearchResponse.Documents.Select(x => x.ResultDocumentType).All(x => string.Equals(ResultDocumentType.Catalog, x, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual("catalog", actualSearchText);
            Assert.IsTrue(isLibraryCatalogSearch);
            Assert.IsTrue(isLibraryCatalogTitleSearch);
        }

        /// <summary>
        /// Scenario: Test get custom filter.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersTest()
        {
            //Arrange
            _mockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterNavigationFilters(1, 1)).IgnoreArguments().Return(CustomFilterSearchNavigationDetails);

            //Act
            var actual = _target.GetCustomFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as List<CustomFilterSearchNavigationViewModel>;
            Assert.IsNotNull(response);
            Assert.AreEqual(12, response[0].Id);
            Assert.AreEqual(CustomNavigations.CustomFilters, response[0].Field);
        }

        /// <summary>
        /// Scenario: Get custom filter no data test.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetCustomFiltersNoDataTest()
        {
            //Arrange
            _mockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterNavigationFilters(1, 1)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.GetCustomFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test get collection navigation filter.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetCollectionNavigationFiltersTest()
        {
            //Arrange
            _mockDossierManagementServiceProxy.Expect(x => x.GetCollectionNavigationFilters(1)).IgnoreArguments().Return(CollectionNavigationFilterDetails);

            //Act
            var actual = _target.GetCollectionNavigationFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as List<CollectionNavigationFilterViewModel>;
            Assert.IsNotNull(response);
            Assert.AreEqual(1, response[0].Id);
            Assert.AreEqual(CustomNavigations.CollectionFilter, response[0].Field);
        }

        /// <summary>
        /// Scenario: Get collection navigation filter no data test.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetCollectionNavigationFiltersNoDataTest()
        {
            //Arrange
            _mockDossierManagementServiceProxy.Expect(x => x.GetCollectionNavigationFilters(1)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.GetCollectionNavigationFilters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test Index action when li admin has triggered nps manually.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new SearchRequest
            {
                SearchText = "recht<",
                NpsUsageType = "first",
                EnableNpsManually = true,
                IsNpsStored = true
            };
            SessionManager.CompanyId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleForNpsFeedbackCampaign(TestUserData.UserId)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.IsTrue(SessionManager.IsEligibleForNpsFeedbackCampaign.HasValue);
            Assert.IsFalse(SessionManager.IsEligibleForNpsFeedbackCampaign.Value);
            Assert.IsTrue(viewModel.SearchRequest.IsTriggeredManually);
            Assert.IsNotNull(viewModel.SearchRequest.NpsUsageType);
            Assert.AreEqual("FIRST", viewModel.SearchRequest.NpsUsageType);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
            Assert.IsTrue(viewModel.SearchRequest.IsNpsStored);
        }

        /// <summary>
        /// Scenario: Test Index action when li admin has triggered nps manually without nps usage type.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyWithoutNpsUsageTypeTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new SearchRequest
            {
                SearchText = "recht<",
                EnableNpsManually = true,
                IsNpsStored = false
            };
            SessionManager.CompanyId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleForNpsFeedbackCampaign(TestUserData.UserId)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.IsTrue(SessionManager.IsEligibleForNpsFeedbackCampaign.HasValue);
            Assert.IsFalse(SessionManager.IsEligibleForNpsFeedbackCampaign.Value);
            Assert.IsTrue(viewModel.SearchRequest.IsTriggeredManually);
            Assert.IsNull(viewModel.SearchRequest.NpsUsageType);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
            Assert.IsFalse(viewModel.SearchRequest.IsNpsStored);
        }

        /// <summary>
        /// Scenario: Test Index action when non li admin has triggered nps manually.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyNonLIAdminTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            var request = new SearchRequest
            {
                SearchText = "recht<",
                NpsUsageType = "first",
                EnableNpsManually = true
            };
            SessionManager.CompanyId = 1;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleForNpsFeedbackCampaign(TestUserData.UserId)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.IsTrue(SessionManager.IsEligibleForNpsFeedbackCampaign.HasValue);
            Assert.IsFalse(SessionManager.IsEligibleForNpsFeedbackCampaign.Value);
            Assert.IsFalse(viewModel.SearchRequest.IsTriggeredManually);
            Assert.IsNull(viewModel.SearchRequest.NpsUsageType);
            MockNpsFeedbackCampaignManager.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method to test get telephone number method.
        /// Expectation: Expected result should have telephone number.
        /// </summary>
        [TestMethod]
        public void GetTelephoneNumberTest()
        {
            //Arrange
            const int userId = 1;
            _mockNpsFeedbackCampaignManager.Expect(x => x.GetTelephoneNumber(userId)).Return("123456").IgnoreArguments();

            //Act
            var actual = _target.GetTelephoneNumber();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual("123456", actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to test get usage type method.
        /// Expectation: Expected result should have usage type.
        /// </summary>
        [TestMethod]
        public void GetUsageTest()
        {
            //Arrange
            const int userId = 1;
            _mockNpsFeedbackCampaignManager.Expect(x => x.GetUsageType(userId)).Return(NpsUsageType.First).IgnoreArguments();

            //Act
            var actual = _target.GetUsageType();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(NpsUsageType.First, actual.Data);
        }

        /// <summary>
        /// Scenario: Test GetLawConversionTable Method when to law name is null.
        /// Expectation: Result should be same as expected. 
        /// </summary>
        [TestMethod]
        public void GetLawConversionTableWithNullToLawNameTest()
        {
            //Arrange
            var documentId = "20672537";
            var response = LawConversionTableResponse;
            response.ToLawName = null;
            _mockSpecialFeatureSearchServiceProxy.Expect(x => x.GetLawConversionTable(null)).Return(response).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.GetLawConversionTable(documentId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LawConversionTableViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.Response);
            Assert.AreEqual(LawConversionTableResponse.LawConversionText, viewModel.Response.LawConversionText);
            Assert.AreEqual(1, viewModel.Response.LawConversions.Count);
            Assert.IsFalse(viewModel.ShowNavigatorLink);
        }

        /// <summary>
        /// Scenario: Test GetLawConversionTable Method when response is null.
        /// Expectation: Result should be same as expected. 
        /// </summary>
        [TestMethod]
        public void GetLawConversionTableWithNullResponseTest()
        {
            //Arrange
            var documentId = "20672537";
            _mockSpecialFeatureSearchServiceProxy.Expect(x => x.GetLawConversionTable(null)).Return(null).IgnoreArguments();
            SessionManager.UserId = 1;

            //Act
            var actual = _target.GetLawConversionTable(documentId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LawConversionTableViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.Response);
            Assert.AreEqual(0, viewModel.Response.LawConversions.Count);
            Assert.IsFalse(viewModel.ShowNavigatorLink);
        }

        /// <summary>
        /// Scenario: Test internal content title search.
        /// Expectation: Result should match with all expectations
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithInternalContentTitleSearchTest()
        {
            //Arrange
            var request = new SearchRequestViewModel
            {
                SearchText = "C#",
                SearchBy = SearchByOption.Title,
                StartOffset = 0,
                SearchType = WebConstants.SearchType.InternalContents
            };
            var actualSearchText = string.Empty;
            var isInternalContentSearch = false;
            var isInternalContentTitleSearch = false;
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(GetInternalContentSearchResponse()).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                actualSearchText = searchRequest.SearchText;
                isInternalContentSearch = searchRequest.SearchOption.IsInternalContentSearch;
                isInternalContentTitleSearch = searchRequest.SearchOption.IsTitleSearch;
                return true;
            }));

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.IsSuccess);
            Assert.AreEqual(null, viewModel.ErrorMessage);
            Assert.AreEqual(2, viewModel.SearchResponse.Count);
            Assert.IsTrue(viewModel.SearchResponse.Documents.Select(x => x.ResultDocumentType).All(x => string.Equals(ResultDocumentType.Default, x, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual("C#", actualSearchText);
            Assert.IsTrue(isInternalContentSearch);
            Assert.IsTrue(isInternalContentTitleSearch);
        }

        /// <summary>
        /// Scenario: Test Index method when wetten document open preference has not been set.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IndexWhenWettenDocumentOpenPreferenceHasNotBeenSetTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht<"
            };
            _mockFeatureLawDocumentOpenPreference.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = 114907;
            SessionManager.IsWettenDocumentOpenPreferenceSet = null;
            _mockUserPreferencesServiceProxy.Expect(x => x.IsWettenDocumentOpenPreferenceSet(114907)).Return(false);

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, viewModel.SearchRequest.Sort);
            Assert.AreEqual(27, viewModel.NavigationLabels.Count);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            _mockUserPreferencesServiceProxy.AssertWasCalled(x => x.IsWettenDocumentOpenPreferenceSet(114907));
        }

        /// <summary>
        /// Scenario: Test Index method when wetten document open preference has been set already.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IndexWhenWettenDocumentOpenPreferenceHasBeenSetTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht<"
            };
            SessionManager.UserId = 114907;
            SessionManager.IsWettenDocumentOpenPreferenceSet = true;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("recht", viewModel.SearchRequest.SearchText);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, viewModel.SearchRequest.Sort);
            Assert.AreEqual(27, viewModel.NavigationLabels.Count);
            Assert.AreEqual(string.Empty, viewModel.ValidationMessage);
            _mockFeatureLawDocumentOpenPreference.AssertWasNotCalled(x => x.IsEnable());
            _mockUserPreferencesServiceProxy.AssertWasNotCalled(x => x.IsWettenDocumentOpenPreferenceSet(114907));
        }

        /// <summary>
        /// Scenario: Test method to open wetten document open preference lightbox.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void OpenWettenDocumentOpenPreferenceTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockUserPreferencesServiceProxy.Expect(x => x.GetWettenDocumentOpenPreference(114907)).Return(DocumentOpenPreferenceType.Source);

            //Act
            var actual = _target.OpenWettenDocumentOpenPreference() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SaveWettenDocumentOpenPreferenceViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(DocumentOpenPreferenceType.Source, viewModel.DocumentOpenPreference);
            Assert.AreEqual(3, viewModel.DocumentOpenPreferences.Count);
            var firstOption = viewModel.DocumentOpenPreferences.ElementAt(0);
            Assert.AreEqual(DocumentOpenPreferenceType.LegalIntelligence, firstOption.Key);
            Assert.AreEqual("Wetten_Document_Open_Preference_LI", firstOption.Value);
            var secondOption = viewModel.DocumentOpenPreferences.ElementAt(1);
            Assert.AreEqual(DocumentOpenPreferenceType.InView, secondOption.Key);
            Assert.AreEqual("Wetten_Document_Open_Preference_Navigator", secondOption.Value);
            var thirdOption = viewModel.DocumentOpenPreferences.ElementAt(2);
            Assert.AreEqual(DocumentOpenPreferenceType.Source, thirdOption.Key);
            Assert.AreEqual("Wetten_Document_Open_Preference_Source", thirdOption.Value);
        }

        /// <summary>
        /// Scenario: Test method to open wetten document open preference lightbox and InView label changes feature is activated.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void OpenWettenDocumentOpenPreferenceWhenInViewLabelChangeFeatureActiveTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockUserPreferencesServiceProxy.Expect(x => x.GetWettenDocumentOpenPreference(114907)).Return(DocumentOpenPreferenceType.Source);
            var expectedDocumentOpenPreferences = new[] { DocumentOpenPreferenceType.LegalIntelligence, DocumentOpenPreferenceType.InView, DocumentOpenPreferenceType.Source };
            _mockFeatureInViewLabelChange.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.OpenWettenDocumentOpenPreference() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SaveWettenDocumentOpenPreferenceViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(DocumentOpenPreferenceType.Source, viewModel.DocumentOpenPreference);
            Assert.AreEqual(3, viewModel.DocumentOpenPreferences.Count);
            CollectionAssert.AreEqual(expectedDocumentOpenPreferences, viewModel.DocumentOpenPreferences.Select(x => x.Key).ToArray());
        }

        /// <summary>
        /// Scenario: Test method to save user preference to open wetten document.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void SaveUserPreferenceToOpenWettenDocumentTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockUserPreferencesServiceProxy.Expect(x => x.UpdateWettenDocumentOpenPreference(null)).IgnoreArguments().Return(ResponseStatus.Success);

            //Act
            var actual = _target.SaveUserPreferenceToOpenWettenDocument(new SaveWettenDocumentOpenPreferenceViewModel { DocumentOpenPreference = DocumentOpenPreferenceType.InView }) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual.Model as SaveWettenDocumentOpenPreferenceViewModel;
            Assert.IsNotNull(actualResponse);
            Assert.AreEqual(MessageType.Success, actualResponse.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test method to save user preference to open wetten document when invalid preference requested.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void SaveUserPreferenceToOpenWettenDocumentWithInvalidPreferenceTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockUserPreferencesServiceProxy.Expect(x => x.UpdateWettenDocumentOpenPreference(null)).IgnoreArguments().Return(ResponseStatus.Invalid);

            //Act
            var actual = _target.SaveUserPreferenceToOpenWettenDocument(new SaveWettenDocumentOpenPreferenceViewModel { DocumentOpenPreference = "ABC" }) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual.Model as SaveWettenDocumentOpenPreferenceViewModel;
            Assert.IsNotNull(actualResponse);
            Assert.AreEqual(MessageType.Warning, actualResponse.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test method to track the option of setup wetten document open has been displayed to user.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void SetWettenDocumentOpenPreferenceTest()
        {
            //Arrange
            SessionManager.UserId = 114907;

            //Act
            var actual = _target.SetWettenDocumentOpenPreference() as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
            _mockUserPreferencesServiceProxy.AssertWasCalled(x => x.SetWettenDocumentOpenPreference(114907));
        }

        /// <summary>
        /// Scenario: Test method to load query assistant with data saved at server side but no data has been saved.
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void LoadQueryAssistantInitialRequestTest()
        {
            //Act
            var actual = _target.LoadQueryAssistant();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to load query assistant with data saved at server side.
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void LoadQueryAssistantTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")";
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            var uniqueSessionId = Guid.NewGuid().ToString();
            var lawAreas = new[] { "Burgerlijk recht", "Verbintenissenrecht" };
            SessionManager.QueryAssistantSearchSessionId = uniqueSessionId;
            var queryAssistantSearch = new QueryAssistantSearch { Query = booleanQuery, SearchDescription = searchDescription };
            queryAssistantSearch.LawAreas.AddRange(lawAreas);
            SessionManager.QueryAssistantSearch = queryAssistantSearch;
            SessionManager.UserId = 114907;

            //Act
            var actual = _target.LoadQueryAssistant();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var actualQueryAssistantSearch = (QueryAssistantViewModel)actual.Data;
            Assert.IsNotNull(actualQueryAssistantSearch);
            Assert.AreEqual(booleanQuery, actualQueryAssistantSearch.Query);
            Assert.AreEqual(searchDescription, actualQueryAssistantSearch.SearchDescription);
            Assert.IsTrue(actualQueryAssistantSearch.LawAreas.Count > 0);
            Assert.IsTrue(actualQueryAssistantSearch.QueryTerms.Count > 0);
        }

        /// <summary>
        /// Scenario: Test method to save user query assistant search related data.
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SaveQueryAssistantSearchTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")";
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            var lawAreas = new[] { "Burgerlijk recht", "Verbintenissenrecht" };
            var deletedQueryTerms = new[] { "McDonalds" };
            var request = new QueryAssistantViewModel { Query = booleanQuery, SearchDescription = searchDescription };
            request.LawAreas.AddRange(lawAreas);
            request.DeletedQueryTerms.AddRange(deletedQueryTerms);
            //Act
            var actual = _target.SaveQueryAssistantSearch(request);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
            Assert.IsNotNull(SessionManager.QueryAssistantSearch);
        }

        /// <summary>
        /// Scenario: Test method to get suggestion on invalid request
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetQueryAssistantSuggestionsWithInvalidDataTest()
        {
            //Act
            var actual = _target.GetQueryAssistantSuggestions(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.GetObject<QueryAssistantViewModel>("Data"));
            Assert.AreEqual("Query_Assistant_Add_Your_Story_Message", actual.GetObject<string>("Message"));
            _mockTextSearchServiceProxy.AssertWasNotCalled(x => x.GetQueryFromQueryAssistant(Arg<QueryAssistantRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test method to get suggestion on invalid request as the requested string length exceeded the limit.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetQueryAssistantSuggestionsWithMaxLengthReachedTest()
        {
            //Arrange
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";

            //Act
            var actual = _target.GetQueryAssistantSuggestions(new StringBuilder(searchDescription.Length * 3).Insert(0, searchDescription, 3).ToString());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.GetObject<QueryAssistantViewModel>("Data"));
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, TextResources.ExceededMaxAllowedCharactersMessage, QueryAssistantSearchSetting.MaxAllowedCharacters), actual.GetObject<string>("Message"));
            _mockTextSearchServiceProxy.AssertWasNotCalled(x => x.GetQueryFromQueryAssistant(Arg<QueryAssistantRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test method to get suggestion but not derived any suggestion.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetQueryAssistantSuggestionsWithNoSuggestionTest()
        {
            //Act
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            _mockTextSearchServiceProxy.Expect(x => x.GetQueryFromQueryAssistant(null)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.GetQueryAssistantSuggestions(searchDescription);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.GetObject<QueryAssistantViewModel>("Data"));
            Assert.AreEqual("Query_Assistant_No_Term_Derived_Message", actual.GetObject<string>("Message"));
            _mockTextSearchServiceProxy.AssertWasCalled(x => x.GetQueryFromQueryAssistant(Arg<QueryAssistantRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test method to get suggestion.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetQueryAssistantSuggestionsTest()
        {
            //Arrange
            var searchSessionId = Guid.NewGuid().ToString();
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            var response = new QueryAssistantResponse { Query = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")", SessionId = searchSessionId };
            response.LawAreas.AddRange(new List<string> { "Burgerlijk recht", "Verbintenissenrecht" });
            _mockTextSearchServiceProxy.Expect(x => x.GetQueryFromQueryAssistant(null)).IgnoreArguments().Return(response);
            _target.TempData[GeneralTempDataKeyName.AutoOpenQueryAssistant] = true;

            //Act
            var actual = _target.GetQueryAssistantSuggestions(searchDescription);

            //Assert
            Assert.IsNotNull(actual);
            var actualQueryAssistantViewModel = actual.GetObject<QueryAssistantViewModel>("Data");
            Assert.IsNotNull(actualQueryAssistantViewModel);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualQueryAssistantViewModel.Query));
            Assert.IsTrue(actualQueryAssistantViewModel.QueryTerms.Count > 0);
            Assert.IsTrue(actualQueryAssistantViewModel.LawAreas.Count > 0);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("Message")));
            Assert.AreEqual(searchSessionId, SessionManager.QueryAssistantSearchSessionId);
            Assert.IsTrue(_target.TempData.ContainsKey(GeneralTempDataKeyName.AutoOpenQueryAssistant));
            Assert.IsFalse((bool)_target.TempData[GeneralTempDataKeyName.AutoOpenQueryAssistant]);
            _mockTextSearchServiceProxy.AssertWasCalled(x => x.GetQueryFromQueryAssistant(Arg<QueryAssistantRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test method to reconstruct boolean query based on parameters where no phrase supplied.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ReconstructBooleanQueryWithoutRemovePhraseTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"")";

            //Act
            var actual = _target.ReconstructBooleanQuery(booleanQuery, null, null);

            //Assert
            Assert.IsNotNull(actual);
            var actualQuery = actual.GetObject<string>("Query");
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(booleanQuery, actualQuery);
            var actualQueryTerms = actual.GetObject<List<string>>("QueryTerms");
            Assert.IsNotNull(actualQueryTerms);
            Assert.AreEqual(3, actualQueryTerms.Count);
        }

        /// <summary>
        /// Scenario: Test method to reconstruct boolean query based on parameters where phrase doesn't exist.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ReconstructBooleanQueryWhenRemovePhraseNotExistTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"")";

            //Act
            var actual = _target.ReconstructBooleanQuery(booleanQuery, null, new List<string> { "recht" });

            //Assert
            Assert.IsNotNull(actual);
            var actualQuery = actual.GetObject<string>("Query");
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(booleanQuery, actualQuery);
            var actualQueryTerms = actual.GetObject<List<string>>("QueryTerms");
            Assert.IsNotNull(actualQueryTerms);
            Assert.AreEqual(3, actualQueryTerms.Count);
        }

        /// <summary>
        /// Scenario: Test method to reconstruct boolean query based on parameters with single phrase remove.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ReconstructBooleanQueryWithSinglePhraseRemovalTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"")";

            //Act
            var actual = _target.ReconstructBooleanQuery(booleanQuery, null, new List<string> { "fastfood" });

            //Assert
            Assert.IsNotNull(actual);
            var actualQuery = actual.GetObject<string>("Query");
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(@"(""McDonalds"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"")", actualQuery);
            var actualQueryTerms = actual.GetObject<List<string>>("QueryTerms");
            Assert.IsNotNull(actualQueryTerms);
            Assert.AreEqual(5, actualQueryTerms.Count);
        }

        /// <summary>
        /// Scenario: Test method to reconstruct boolean query based on parameters to remove all phrases.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ReconstructBooleanQueryWhenRemoveAllPhraseTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"")";

            //Act
            var actual = _target.ReconstructBooleanQuery(booleanQuery, null, new List<string> { "McDonalds", "fastfood", "restaurant" });

            //Assert            
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("Query")));
            var actualQueryTerms = actual.GetObject<List<string>>("QueryTerms");
            Assert.IsNotNull(actualQueryTerms);
            Assert.AreEqual(0, actualQueryTerms.Count);
        }

        /// <summary>
        /// Scenario: Test method to reconstruct boolean query based on parameters with multiple phrases remove.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ReconstructBooleanQueryRemovePhraseFromDifferentGroupTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"")";

            //Act
            var actual = _target.ReconstructBooleanQuery(booleanQuery, null, new List<string> { "McDonalds", "drank" });

            //Assert            
            Assert.IsNotNull(actual);
            var actualQuery = actual.GetObject<string>("Query");
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(@"(""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""bier"")", actualQuery);
            var actualQueryTerms = actual.GetObject<List<string>>("QueryTerms");
            Assert.IsNotNull(actualQueryTerms);
            Assert.AreEqual(4, actualQueryTerms.Count);
        }

        /// <summary>
        /// Scenario: Test method to reconstruct boolean query based on parameters with multiple phrases remove.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ReconstructBooleanQueryTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"")";

            //Act
            var actual = _target.ReconstructBooleanQuery(booleanQuery, null, new List<string> { "McDonalds", "restaurant", "fastfood" });

            //Assert            
            Assert.IsNotNull(actual);
            var actualQuery = actual.GetObject<string>("Query");
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(@"(""alcohol"" OR ""drank"" OR ""bier"")", actualQuery);
            var actualQueryTerms = actual.GetObject<List<string>>("QueryTerms");
            Assert.IsNotNull(actualQueryTerms);
            Assert.AreEqual(3, actualQueryTerms.Count);
        }

        /// <summary>
        /// Scenario: Test method to reconstruct boolean query based on parameters with add new keyword and remove multiple.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ReconstructBooleanQueryWithAddAndRemoveKeywordRequestTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"")";
            const string expectedQuery = @"((""McDonalds"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"")) AND ""fiets""";

            //Act
            var actual = _target.ReconstructBooleanQuery(booleanQuery, "fiets", new List<string> { "fastfood" });

            //Assert            
            Assert.IsNotNull(actual);
            var actualQuery = actual.GetObject<string>("Query");
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
            var actualQueryTerms = actual.GetObject<List<string>>("QueryTerms");
            Assert.IsNotNull(actualQueryTerms);
            Assert.AreEqual(6, actualQueryTerms.Count);
            var maxLengthExceededMessage = actual.GetObject<string>("Message");
            Assert.IsTrue(string.IsNullOrWhiteSpace(maxLengthExceededMessage));
        }

        /// <summary>
        /// Scenario: Test method to reconstruct boolean query based on parameters with add new keyword and remove multiple but minimum length exceeded.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ReconstructBooleanQueryWithAddAndRemoveKeywordRequestAndLengthExceededTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood restaurant"") AND (""teveelalcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"" OR ""alcoholintoxicatie"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""alcoholwetgeving"")";
            const string expectedQuery = @"(""McDonalds"" OR ""fastfood restaurant"") AND (""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"" OR ""alcoholintoxicatie"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""alcoholwetgeving"")";

            //Act
            var actual = _target.ReconstructBooleanQuery(booleanQuery, "fiets", new List<string> { "teveelalcohol" });

            //Assert            
            Assert.IsNotNull(actual);
            var actualQuery = actual.GetObject<string>("Query");
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
            var actualQueryTerms = actual.GetObject<List<string>>("QueryTerms");
            Assert.IsNotNull(actualQueryTerms);
            Assert.AreEqual(11, actualQueryTerms.Count);
            var maxLengthExceededMessage = actual.GetObject<string>("Message");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(maxLengthExceededMessage));
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, TextResources.ExceededMaxAllowedCharactersMessage, QueryAssistantSearchSetting.MaxAllowedCharacters), maxLengthExceededMessage);
        }

        /// <summary>
        /// Scenario: Test method to validate boolean query when supplied value exceeded the maximum limit.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ValidateBooleanQueryWhenBooleanQueryLengthExceedTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""alcoholwetgeving"" OR ""McDonalds"")";

            //Act
            var actual = _target.ValidateBooleanQuery(booleanQuery);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("IsValid"));
            var actualNewFilters = actual.GetObject<List<string>>("NewFilters");
            Assert.IsNotNull(actualNewFilters);
            Assert.IsTrue(actualNewFilters.Count == 0);
            var maxLengthExceededMessage = actual.GetObject<string>("Message");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(maxLengthExceededMessage));
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, TextResources.ExceededMaxAllowedCharactersMessage, QueryAssistantSearchSetting.MaxAllowedCharacters), maxLengthExceededMessage);
        }

        /// <summary>
        /// Scenario: Test method to validate boolean query with invalid syntax.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ValidateBooleanQueryWithInvalidBooleanQuerySyntaxTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" NOT OR ""restaurant"")";

            //Act
            var actual = _target.ValidateBooleanQuery(booleanQuery);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("IsValid"));
            var actualNewFilters = actual.GetObject<List<string>>("NewFilters");
            Assert.IsNotNull(actualNewFilters);
            Assert.IsTrue(actualNewFilters.Count == 0);
            Assert.AreEqual("Incorrect Syntax. Please provide valid syntax in the search text.", actual.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test method to validate boolean query.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ValidateBooleanQueryTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")";

            //Act
            var actual = _target.ValidateBooleanQuery(booleanQuery);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.GetObject<bool>("IsValid"));
            var actualNewFilters = actual.GetObject<List<string>>("NewFilters");
            Assert.IsNotNull(actualNewFilters);
            Assert.IsTrue(actualNewFilters.Count == 15);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.GetObject<string>("Message")));
        }

        /// <summary>
        /// Scenario: Test method to search with query assistant feature with invalid boolean query syntax.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void PerformQueryAssistantSearchWithInvalidQuerySyntaxTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            SessionManager.QueryAssistantSearchSessionId = Guid.NewGuid().ToString();
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")";
            var request = new QueryAssistantViewModel { Query = booleanQuery, SearchDescription = searchDescription };
            request.DeletedQueryTerms.AddRange(new List<string>() { "McDonalds" });
            request.LawAreas.AddRange(new List<string> { "Burgerlijk recht", "Verbintenissenrecht" });

            //Act
            var actual = _target.PerformQueryAssistantSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("IsValid"));
            Assert.AreEqual("Incorrect Syntax. Please provide valid syntax in the search text.", actual.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test method to search without search description.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void PerformQueryAssistantSearchWhenSearchDescriptionIsEmptyTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            SessionManager.QueryAssistantSearchSessionId = Guid.NewGuid().ToString();
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"")";
            var request = new QueryAssistantViewModel { Query = booleanQuery, SearchDescription = string.Empty };
            request.DeletedQueryTerms.AddRange(new List<string>() { "McDonalds", "fastfood", "restaurant" });
            request.LawAreas.AddRange(new List<string> { "Burgerlijk recht", "Verbintenissenrecht" });

            //Act
            var actual = _target.PerformQueryAssistantSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("IsValid"));
            Assert.AreEqual("Query_Assistant_Add_Your_Story_Message", actual.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test method to search with query assistant when boolean query limit reached.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void PerformQueryAssistantSearchWhenBooleanQueryMaxLimitReachedTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            SessionManager.QueryAssistantSearchSessionId = Guid.NewGuid().ToString();
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""McDonalds"" OR ""fastfood restaurant"") AND (""teveel alcohol"" OR ""McDonalds"" OR ""overmatig alcoholgebruik"" OR ""alcoholintoxicatie"") AND (""aansprakelijkheid"" OR ""schadevergoeding"" OR ""letselschade"") AND (""McDonalds"") AND (""McDonalds"" OR ""fastfood restaurant"") AND (""horeca"" OR ""vergunning"" OR ""alcoholwetgeving"" OR ""McDonalds"") OR (""alcoholwetgeving"" OR ""McDonalds"")";
            var request = new QueryAssistantViewModel { Query = booleanQuery, SearchDescription = searchDescription };
            request.LawAreas.AddRange(new List<string> { "Burgerlijk recht", "Verbintenissenrecht" });

            //Act
            var actual = _target.PerformQueryAssistantSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("IsValid"));
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, TextResources.ExceededMaxAllowedCharactersMessage, QueryAssistantSearchSetting.MaxAllowedCharacters), actual.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test method to search when query assistant session has not been set before performing search.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void PerformQueryAssistantSearchWhenSessionNotSetTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")";
            var request = new QueryAssistantViewModel { Query = booleanQuery, SearchDescription = searchDescription };
            request.DeletedQueryTerms.AddRange(new List<string>() { "McDonalds" });
            request.LawAreas.AddRange(new List<string> { "Burgerlijk recht", "Verbintenissenrecht" });

            //Act
            var actual = _target.PerformQueryAssistantSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("IsValid"));
            Assert.AreEqual("Invalid_Request_Message", actual.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test method to search when all terms have been removed.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void PerformQueryAssistantSearchWhenAllTermsRemovedTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            SessionManager.QueryAssistantSearchSessionId = Guid.NewGuid().ToString();
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"")";
            var request = new QueryAssistantViewModel { Query = booleanQuery, SearchDescription = searchDescription };
            request.DeletedQueryTerms.AddRange(new List<string>() { "McDonalds", "fastfood", "restaurant" });
            request.LawAreas.AddRange(new List<string> { "Burgerlijk recht", "Verbintenissenrecht" });

            //Act
            var actual = _target.PerformQueryAssistantSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("IsValid"));
            Assert.AreEqual("Query_Assistant_Required_Boolean_Query_Message", actual.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test method to search with query assistant when boolean query limit reached.
        /// Expectation:Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void PerformQueryAssistantSearchWithInvalidBooleanQueryTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            SessionManager.CompanyId = 1;
            SessionManager.QueryAssistantSearchSessionId = Guid.NewGuid().ToString();
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")";
            const string expectedBooleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")";
            var request = new QueryAssistantViewModel { Query = booleanQuery, SearchDescription = searchDescription };
            var requestOld = new QueryAssistantViewModel { Query = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"")", SearchDescription = searchDescription };
            requestOld.LawAreas.Add("test");
            SessionManager.QueryAssistantSearch = requestOld;
            request.LawAreas.AddRange(new List<string> { "Burgerlijk recht", "Verbintenissenrecht" });
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.PerformQueryAssistantSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.GetObject<bool>("IsValid"));
            Assert.AreEqual($"/search?st={WebConstants.SearchType.QueryAssistantSearch}", actual.GetObject<string>("RedirectUrl"));
            Assert.IsNotNull(SessionManager.QueryAssistantSearch);
            Assert.AreEqual(searchDescription, SessionManager.QueryAssistantSearch.SearchDescription);
            Assert.AreEqual(expectedBooleanQuery, SessionManager.QueryAssistantSearch.Query);
            Assert.IsTrue(SessionManager.QueryAssistantSearch.LawAreas.Count > 0);
        }

        /// <summary>
        /// Scenario: Test Index method with invalid query assistant search has been performed.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IndexWithInvalidQueryAssistantSearchTest()
        {
            //Arrange
            var request = new SearchRequest { SearchType = WebConstants.SearchType.QueryAssistantSearch };
            SessionManager.UserId = 114907;

            //Act
            var actual = _target.Index(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index method when query assistant search has been performed.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IndexWithQueryAssistantSearchTest()
        {
            //Arrange
            var request = new SearchRequest { SearchType = WebConstants.SearchType.QueryAssistantSearch, EnableNpsManually = false };
            SessionManager.QueryAssistantSearchSessionId = Guid.NewGuid().ToString();
            _mockFeatureJustibot.Expect(x => x.IsEnable()).Return(objToReturn: true);
            var queryAssistantSearch = new QueryAssistantSearch { Query = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")", SearchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022." };
            SessionManager.QueryAssistantSearch = queryAssistantSearch;
            SessionManager.UserId = 114907;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebConstants.SearchType.QueryAssistantSearch, viewModel.SearchRequest.SearchType);
            Assert.IsNotNull(viewModel.SearchRequest.QueryAssistantSearchText);
        }

        /// <summary>
        /// Scenario: Test Index method when query assistant search has been reset by user and search result page render with basic search context.
        /// Expectation:Result should match with expected.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IndexWhenResetQueryAssistantSearchTest()
        {
            //Arrange
            var request = new SearchRequest { SearchText = "*" };            
            _mockFeatureJustibot.Expect(x => x.IsEnable()).Return(true);            
            SessionManager.UserId = 114907;
            SessionManager.QueryAssistantSearch = null;
            SessionManager.QueryAssistantSearchSessionId = null;            
            _target.TempData[GeneralTempDataKeyName.AutoOpenQueryAssistant] = true;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");            
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
            Assert.IsNotNull(viewModel.SearchRequest);
            Assert.IsTrue(viewModel.SearchRequest.AutoOpenQueryAssistant);
            Assert.AreEqual("*", viewModel.SearchRequest.SearchText);
            Assert.IsTrue(string.IsNullOrWhiteSpace(viewModel.SearchRequest.QueryAssistantSearchText));
        }

        /// <summary>
        /// Scenario: Test SearchDocument method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithQueryAssistantSearchTest()
        {
            //Arrange
            LI.Model.BusinessModel.SearchV2.SearchRequest actualSearchRequest = null;
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")";
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            var request = new SearchRequestViewModel { SearchType = WebConstants.SearchType.QueryAssistantSearch };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                actualSearchRequest = searchRequest;
                return true;
            }));
            var uniqueSessionId = Guid.NewGuid().ToString();
            var lawAreas = new[] { "Burgerlijk recht", "Verbintenissenrecht" };
            SessionManager.QueryAssistantSearchSessionId = uniqueSessionId;
            var queryAssistantSearch = new QueryAssistantSearch { Query = booleanQuery, SearchDescription = searchDescription };
            queryAssistantSearch.LawAreas.AddRange(lawAreas);
            SessionManager.QueryAssistantSearch = queryAssistantSearch;
            SessionManager.UserId = 114907;

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.IsSuccess);
            Assert.IsNotNull(SessionManager.QueryAssistantSearch);
            Assert.IsNotNull(actualSearchRequest);
            Assert.AreEqual(booleanQuery, actualSearchRequest.SearchText);
            Assert.AreEqual(uniqueSessionId, actualSearchRequest.SearchRequestId);
            CollectionAssert.AreEqual(lawAreas, actualSearchRequest.LawAreas.ToArray());
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsNull(viewModel.ValidationMessage);
            Assert.IsNull(viewModel.ErrorMessage);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithInvalidQueryAssistantSearchTest()
        {
            //Arrange
            LI.Model.BusinessModel.SearchV2.SearchRequest actualSearchRequest = null;
            var request = new SearchRequestViewModel { SearchType = WebConstants.SearchType.QueryAssistantSearch };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                actualSearchRequest = searchRequest;
                return true;
            }));
            SessionManager.UserId = 114907;
            SessionManager.QueryAssistantSearchSessionId = Guid.NewGuid().ToString();
            SessionManager.QueryAssistantSearch = null;

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsFalse(viewModel.IsSuccess);
            Assert.IsNotNull(viewModel.ValidationMessage);
            Assert.AreEqual("Invalid_Request_Message", viewModel.ValidationMessage);
            _mockTextSearchServiceProxy.AssertWasNotCalled(x => x.Execute(Arg<LI.Model.BusinessModel.SearchV2.SearchRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test Index method when similar case search has been performed when associated feature is not active.
        /// Expectation:Result should match with expected.
        /// </summary>        
        [TestMethod]
        public void IndexWhenSimilarCaseSearchFeatureIsInactiveTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockFeatureEnhancedJurisprudenceViewer.Expect(x => x.IsEnable()).Return(false);

            //Act
            var actual = _target.Index(new SearchRequest { ParallelPrecedentsDocumentId = "4425326", ParallelPrecedentsSearchSessionId = "a-b-c" }) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.SearchRequest);
            Assert.IsNull(viewModel.SearchRequest.SimilarCaseSearch);
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
        }

        /// <summary>
        /// Scenario: Test Index method when similar case search has been performed.
        /// Expectation:Result should match with expected.
        /// </summary>        
        [TestMethod]
        public void IndexWithSimilarCaseSearchTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            var chunkIds = new[] { "12523", "52426", "55462" };
            _mockFeatureEnhancedJurisprudenceViewer.Expect(x => x.IsEnable()).Return(true);
            _target.TempData[GeneralTempDataKeyName.SimilarDocumentChunkIds] = chunkIds;


            //Act
            var actual = _target.Index(new SearchRequest { ParallelPrecedentsDocumentId = "4425326", ParallelPrecedentsSearchSessionId = "a-b-c" }) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.SearchRequest);
            Assert.IsNotNull(viewModel.SearchRequest.SimilarCaseSearch);
            Assert.AreEqual("4425326", viewModel.SearchRequest.SimilarCaseSearch.SourceDocumentId);
            CollectionAssert.AreEqual(chunkIds, viewModel.SearchRequest.SimilarCaseSearch.ChunkIds.ToArray());
            Assert.AreEqual(WebConstants.SearchType.BasicSearch, viewModel.SearchRequest.SearchType);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method when associated feature is not active and search performed as basic search.
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWhenSimilarCaseSearchFeatureInactiveTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockFeatureEnhancedJurisprudenceViewer.Expect(x => x.IsEnable()).Return(false);
            LI.Model.BusinessModel.SearchV2.SearchRequest actualSearchRequest = null;
            var request = new SearchRequestViewModel { SearchType = WebConstants.SearchType.BasicSearch, SimilarCaseSearch = new SimilarCaseSearchViewModel { SourceDocumentId = "4425326" } };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                actualSearchRequest = searchRequest;
                return true;
            }));

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.IsSuccess);
            Assert.IsNotNull(actualSearchRequest);
            Assert.AreEqual(LI.Core.Common.Constants.SearchType.Basic, actualSearchRequest.SearchType);
            Assert.IsNull(actualSearchRequest.SimilarCaseSearch);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsFalse(actualSearchRequest.SearchOption.PreventNavigation);
            Assert.IsTrue(string.IsNullOrWhiteSpace(viewModel.ValidationMessage));
            Assert.IsNull(viewModel.ErrorMessage);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithSimilarCaseSearchWithoutChunkIdTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockFeatureEnhancedJurisprudenceViewer.Expect(x => x.IsEnable()).Return(true);
            LI.Model.BusinessModel.SearchV2.SearchRequest actualSearchRequest = null;
            var request = new SearchRequestViewModel { SearchType = WebConstants.SearchType.BasicSearch, SimilarCaseSearch = new SimilarCaseSearchViewModel { SourceDocumentId = "4425326" } };
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                actualSearchRequest = searchRequest;
                return true;
            }));

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.IsSuccess);
            Assert.IsNotNull(actualSearchRequest);
            Assert.AreEqual(LI.Core.Common.Constants.SearchType.Basic, actualSearchRequest.SearchType);
            Assert.IsNotNull(actualSearchRequest.SimilarCaseSearch);
            Assert.AreEqual("4425326", actualSearchRequest.SimilarCaseSearch.SourceDocumentId);
            Assert.IsTrue(actualSearchRequest.SimilarCaseSearch.ChunkIds.Count == 0);
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsTrue(actualSearchRequest.SearchOption.PreventGrouping);
            Assert.IsTrue(actualSearchRequest.SearchOption.PreventScenarioSearch);
            Assert.IsTrue(actualSearchRequest.SearchOption.PreventNavigation);
            Assert.IsTrue(string.IsNullOrWhiteSpace(viewModel.ValidationMessage));
            Assert.IsNull(viewModel.ErrorMessage);
        }

        /// <summary>
        /// Scenario: Test SearchDocument method
        /// Expectation:Result should match with expected.
        /// </summary>
        [TestMethod]
        public void SearchDocumentWithSimilarCaseSearchWithChunkIdTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockFeatureEnhancedJurisprudenceViewer.Expect(x => x.IsEnable()).Return(true);
            LI.Model.BusinessModel.SearchV2.SearchRequest actualSearchRequest = null;
            var chunkIds = new[] { "12523", "52426", "55462" };
            var request = new SearchRequestViewModel { SearchType = WebConstants.SearchType.BasicSearch, SimilarCaseSearch = new SimilarCaseSearchViewModel { SourceDocumentId = "4425326" } };
            request.SimilarCaseSearch.ChunkIds.AddRange(chunkIds);
            _mockTextSearchServiceProxy.Expect(x => x.Execute(null)).Return(new SearchResponse { Count = 10 }).IgnoreArguments().Callback(new Func<LI.Model.BusinessModel.SearchV2.SearchRequest, bool>(searchRequest =>
            {
                actualSearchRequest = searchRequest;
                return true;
            }));

            //Act
            var actual = _target.SearchDocuments(request);

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Data as SearchResultViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsTrue(viewModel.IsSuccess);
            Assert.IsNotNull(actualSearchRequest);
            Assert.IsNotNull(actualSearchRequest.SimilarCaseSearch);
            Assert.AreEqual(LI.Core.Common.Constants.SearchType.Basic, actualSearchRequest.SearchType);
            Assert.AreEqual("4425326", actualSearchRequest.SimilarCaseSearch.SourceDocumentId);
            CollectionAssert.AreEqual(chunkIds, actualSearchRequest.SimilarCaseSearch.ChunkIds.ToArray());
            Assert.AreEqual(10, viewModel.SearchResponse.Count);
            Assert.IsTrue(actualSearchRequest.SearchOption.PreventGrouping);
            Assert.IsTrue(actualSearchRequest.SearchOption.PreventScenarioSearch);
            Assert.IsTrue(actualSearchRequest.SearchOption.PreventNavigation);
            Assert.IsTrue(string.IsNullOrWhiteSpace(viewModel.ValidationMessage));
            Assert.IsNull(viewModel.ErrorMessage);
        }

        /// <summary>
        /// Scenario: Test method When requested to save query assistant feedback.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveQueryAssistantFeedbackRequestTest()
        {
            //Arrange
            var trackingId = Guid.NewGuid().ToString();
            var request = new NpsFeedbackViewModel
            {
                Url = "https://localhost/LIWeb/search?st=qas&sort=RELEVANCE_DESC",
                Score = 8,
                TriggeredFrom = FeedbackTriggerType.QueryAssistant,
                TrackingId = trackingId,
                FeedbackCampaignCode = FeedbackCampaignCode.QueryAssistant
            };
            request.SurveyDrivers.AddRange(new List<NpsFeedbackCampaignDriverData> { new NpsFeedbackCampaignDriverData { Code = QueryAssistantFeedbackCode.TooSpecific } });
            _mockNpsFeedbackCampaignManager.Expect(x => x.SaveFeedbackCampaign(new NpsFeedbackRequest())).IgnoreArguments();

            //Act
            var actual = _target.SaveNpsFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method When requested to save query assistant feedback for invalid code.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveQueryAssistantFeedbackRequestForInvalidCodeTest()
        {
            //Arrange
            var trackingId = Guid.NewGuid().ToString();
            var request = new NpsFeedbackViewModel
            {
                Url = "https://localhost/LIWeb/search?st=qas&sort=RELEVANCE_DESC",
                Score = 8,
                TriggeredFrom = FeedbackTriggerType.QueryAssistant,
                TrackingId = trackingId,
                FeedbackCampaignCode = FeedbackCampaignCode.QueryAssistant
            };
            request.SurveyDrivers.AddRange(new List<NpsFeedbackCampaignDriverData> { new NpsFeedbackCampaignDriverData { Code = "TEST" } });
            _mockNpsFeedbackCampaignManager.Expect(x => x.SaveFeedbackCampaign(new NpsFeedbackRequest())).IgnoreArguments();

            //Act
            var actual = _target.SaveNpsFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test reset query assistant method.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void ResetQueryAssistantTest()
        {
            //Arrange
            const string booleanQuery = @"(""McDonalds"" OR ""fastfood"" OR ""restaurant"") AND (""alcohol"" OR ""drank"" OR ""bier"") AND (""overmatig"" OR ""teveel"" OR ""sterk"") AND (""aansprakelijkheid"" OR ""aanklagen"" OR ""schadevergoeding"") AND (""letsel"" OR ""ongeval"" OR ""gebroken pols"")";
            const string searchDescription = "Ruud Koorevaar was bier aan het drinken bij het restaurant  McDonalds in Rotterdam and ze gaven hem er tien, wat veels te veel was. Hij viel op de parkeerplaats, weet niet zeker waarover, terwijl ze aan het vertrekken waren en brak zijn pols. Kan Ruud McDonalds aanklagen voor hem teveel bier serveren? Het bier was ook veel sterker dan als je normaal zou verwachten. Dit gebeurde op 1 juli 2022.";
            var uniqueSessionId = Guid.NewGuid().ToString();
            var lawAreas = new[] { "Burgerlijk recht", "Verbintenissenrecht" };
            SessionManager.QueryAssistantSearchSessionId = uniqueSessionId;
            var queryAssistantSearch = new QueryAssistantSearch { Query = booleanQuery, SearchDescription = searchDescription };
            queryAssistantSearch.LawAreas.AddRange(lawAreas);
            SessionManager.QueryAssistantSearch = queryAssistantSearch;

            //Act
            _target.ResetQueryAssistant();

            //Assert
            Assert.IsNull(SessionManager.QueryAssistantSearchSessionId);
            Assert.IsNull(SessionManager.QueryAssistantSearch);
            Assert.IsTrue((bool)_target.TempData[GeneralTempDataKeyName.AutoOpenQueryAssistant]);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the snippets.
        /// </summary>
        /// <value>
        /// The snippets.
        /// </value>
        private static ICollection<DocumentSnippet> Snippets =>
            new List<DocumentSnippet>
            {
                new DocumentSnippet {DocumentId = "4587954",Snippets = { "Text-1","Text-2" }},
                new DocumentSnippet {DocumentId = "4587955",Snippets = { "Text-3","Text-4" }}
            };

        /// <summary>
        /// Gets the get document option request.
        /// </summary>
        /// <value>
        /// The get document option request.
        /// </value>
        private static DocumentOptionViewModel GetDocumentOptionRequest
        {
            get
            {
                var documentOptionRequests = new DocumentOptionViewModel { SearchType = "bs" };

                var objDocumentOptionMetadata = new DocumentOptionMetadata { DocumentId = "19387950" };
                objDocumentOptionMetadata.Sources.Add("Rechtspraak.nl");
                documentOptionRequests.DocumentOptionMetadata.Add(objDocumentOptionMetadata);
                objDocumentOptionMetadata = new DocumentOptionMetadata { DocumentId = "19393067" };
                objDocumentOptionMetadata.Sources.Add("Rechtspraak.nl");
                documentOptionRequests.DocumentOptionMetadata.Add(objDocumentOptionMetadata);
                objDocumentOptionMetadata = new DocumentOptionMetadata { DocumentId = "19393069" };
                objDocumentOptionMetadata.Sources.Add("Rechtspraak.nl");
                documentOptionRequests.DocumentOptionMetadata.Add(objDocumentOptionMetadata);

                objDocumentOptionMetadata = new DocumentOptionMetadata { DocumentId = null, IsSourcePreview = true };
                objDocumentOptionMetadata.Sources.Add("Aansprakelijkheid in belastingzaken");
                documentOptionRequests.DocumentOptionMetadata.Add(objDocumentOptionMetadata);
                objDocumentOptionMetadata = new DocumentOptionMetadata { DocumentId = null, IsSourcePreview = true };
                objDocumentOptionMetadata.Sources.Add("Beroep in cassatie");
                documentOptionRequests.DocumentOptionMetadata.Add(objDocumentOptionMetadata);
                objDocumentOptionMetadata = new DocumentOptionMetadata { DocumentId = null, IsSourcePreview = true };
                objDocumentOptionMetadata.Sources.Add("Civiel appel");
                documentOptionRequests.DocumentOptionMetadata.Add(objDocumentOptionMetadata);

                return documentOptionRequests;
            }
        }

        /// <summary>
        /// Gets the get document option response.
        /// </summary>
        /// <value>
        /// The get document option response.
        /// </value>
        private static DocumentOptionResponse GetDocumentOptionResponse
        {
            get
            {
                var objDocumentOptionResponse = new DocumentOptionResponse();
                objDocumentOptionResponse.DocumentOptionResponseMetadata.Add(new DocumentOptionResponseMetadata
                {
                    DocumentId = "19387950",
                    PermalinkUrl = "documents/19387950",
                    WithoutHighlightingUrl = "documents/19387950?srcfrm=bs&hl=0",
                    WithoutFallbackUrl = "documents/19387950?srcfrm=bs&fb=0"
                });
                objDocumentOptionResponse.DocumentOptionResponseMetadata.Add(new DocumentOptionResponseMetadata
                {
                    DocumentId = "19393067",
                    PermalinkUrl = "documents/19393067",
                    WithoutHighlightingUrl = "documents/19393067?srcfrm=bs&hl=0",
                    WithoutFallbackUrl = "documents/19393067?srcfrm=bs&fb=0"
                });
                objDocumentOptionResponse.DocumentOptionResponseMetadata.Add(new DocumentOptionResponseMetadata
                {
                    DocumentId = "19393069",
                    PermalinkUrl = "documents/19393069",
                    WithoutHighlightingUrl = "documents/19393069?srcfrm=bs&hl=0",
                    WithoutFallbackUrl = "documents/19393069?srcfrm=bs&fb=0"
                });
                objDocumentOptionResponse.DocumentOptionResponseMetadata.Add(new DocumentOptionResponseMetadata
                {
                    Source = "Aansprakelijkheid in belastingzaken",
                    ShowInOriginalSource = true
                });
                objDocumentOptionResponse.DocumentOptionResponseMetadata.Add(new DocumentOptionResponseMetadata
                {
                    Source = "Beroep in cassatie",
                    ShowInOriginalSource = true
                });
                objDocumentOptionResponse.DocumentOptionResponseMetadata.Add(new DocumentOptionResponseMetadata
                {
                    Source = "Civiel appel",
                    ShowInOriginalSource = true
                });
                return objDocumentOptionResponse;
            }
        }

        /// <summary>
        /// Interesting the term response.
        /// </summary>
        /// <value>Returns interesting term response.</value>
        private static InterestingTermResponse InterestingTermResponse
        {
            get
            {
                var response = new InterestingTermResponse { DocumentId = "10000001" };
                response.Terms.AddRange(InterestingTerm);
                return response;
            }
        }

        /// <summary>
        /// Gets the interesting term.
        /// </summary>
        /// <value>
        /// The interesting term.
        /// </value>
        private static ICollection<string> InterestingTerm
        {
            get { return new List<string> { "Gràpes", "Pàpàyà", "Blackberry", "Mango", "Banana", "Dàte", "Custard apple", "Apple" }.OrderBy(x => x).ToList(); }
        }

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <value>
        /// The document bookmarks.
        /// </value>
        private static ICollection<DocumentBookmark> DocumentBookmarks => new List<DocumentBookmark>
        {
            new DocumentBookmark{ Name = "INHOUDSOPGAVE",SourceId = 11482283,PageNumber = 10 },
            new DocumentBookmark{ Name = null, SourceId = 11482283,PageNumber = 12 }
        };

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>Returns document.</returns>
        private static LI.Model.BusinessModel.SearchV2.Document GetDocument()
        {
            var document = new LI.Model.BusinessModel.SearchV2.Document { Id = "123456" };
            document.SpecialFeatureLinks.Add(new SpecialFeatureLink { Name = "NL_VERSION_LINK", DisplayLabel = "Versie 01-03-2019", Action = SpecialFeatureLinkAction.VersionLink, Url = "https://wetten.overheid.nl/BWBR0001886/geldigheidsdatum_19-03-2019" });
            return document;
        }

        /// <summary>
        /// Gets the library catalog search response.
        /// </summary>
        /// <returns>
        /// Returns Search response
        /// </returns>
        private static SearchResponse GetLibraryCatalogSearchResponse()
        {
            var documents = GetLibraryCatalogDocuments();
            var searchResponse = new SearchResponse { Count = documents.Count };
            searchResponse.Documents.AddRange(documents);
            return searchResponse;
        }

        /// <summary>
        /// Gets the catalog search with book code search response.
        /// </summary>
        /// <returns>Return search response when book code catalog search performed.</returns>
        private static SearchResponse GetCatalogSearchWithBookCodeSearchResponse()
        {
            var documents = GetLibraryCatalogDocumentViaBookCode();
            var searchResponse = new SearchResponse { Count = documents.Count };
            searchResponse.Documents.AddRange(documents);
            return searchResponse;
        }

        /// <summary>
        /// Gets the library catalog documents.
        /// </summary>
        /// <returns>
        /// Returns library catalog documents
        /// </returns>
        private static ICollection<LI.Model.BusinessModel.SearchV2.Document> GetLibraryCatalogDocuments()
        {
            return new List<LI.Model.BusinessModel.SearchV2.Document>
            {
                new LI.Model.BusinessModel.SearchV2.Document{ Id = "1", ResultDocumentType = ResultDocumentType.Catalog },
                new LI.Model.BusinessModel.SearchV2.Document{ Id = "2", ResultDocumentType = ResultDocumentType.Catalog }
            };
        }

        /// <summary>
        /// Gets the library catalog document via book code.
        /// </summary>
        /// <returns>Returns library catalog document based on book code.</returns>
        private static ICollection<LI.Model.BusinessModel.SearchV2.Document> GetLibraryCatalogDocumentViaBookCode()
        {
            return new List<LI.Model.BusinessModel.SearchV2.Document>
            {
                new LI.Model.BusinessModel.SearchV2.Document{ Id = "1", ResultDocumentType = ResultDocumentType.Catalog }
            };
        }

        /// <summary>
        /// Gets the special feature links.
        /// </summary>
        /// <value>
        /// The special feature links.
        /// </value>
        private static ICollection<SpecialFeatureLink> SpecialFeatureLinks
        {
            get
            {
                var specialFeatures = new List<SpecialFeatureLink>
                {
                    new SpecialFeatureLink {Name = "LAW_HISTORY", DisplayLabel = "Geschiedenis", Action = SpecialFeatureLinkAction.Search, Url = null},
                    new SpecialFeatureLink {Name = "WHAT", DisplayLabel = "Overzicht", Action = SpecialFeatureLinkAction.VersionLink, Url = null}
                };
                return specialFeatures;
            }
        }

        /// <summary>
        /// Gets the parliament summary response.
        /// </summary>
        /// <value>
        /// The parliament summary response.
        /// </value>
        public static ParliamentSummaryResponse ParliamentSummaryResponse
        {
            get
            {
                var parliamentSummaryResponse = new ParliamentSummaryResponse
                {
                    DocumentTitle = "Burgerlijk Wetboek Boek 1 - Artikel 1",
                    IssuingInstitution = "Veiligheid en Justitie",
                    LawId = "BWBR0002656",
                    Synonyms = "Burgerlijk Wetboek Boek 1 - Artikel 1"
                };
                return parliamentSummaryResponse;
            }
        }

        /// <summary>
        /// Gets the document special feature.
        /// </summary>
        /// <value>
        /// The document special feature.
        /// </value>
        private static ICollection<DocumentSpecialFeature> DocumentSpecialFeature
        {
            get
            {
                var documentSpecialOptions = new List<DocumentSpecialFeature>();
                var firstDocumentOptions = new DocumentSpecialFeature { DocumentId = "2001" };
                firstDocumentOptions.SpecialFeatures.AddRange(SpecialFeatureLinks);
                documentSpecialOptions.Add(firstDocumentOptions);
                return documentSpecialOptions;
            }
        }

        /// <summary>
        /// Gets the decaf information.
        /// </summary>
        /// <value>
        /// The decaf information.
        /// </value>
        private static LI.Model.BusinessModel.Documents.DecafInformation DecafInformation
        {
            get
            {
                var decafInformation = new LI.Model.BusinessModel.Documents.DecafInformation
                {
                    IsAccessible = true,
                    DecafMetadata = { new DecafMetadata
                    {
                        Claims = {
                            new DecafData { Label = "verzoek in hoger beroep: wijziging van de door de lagere rechter vastgestelde einddatum van de arbeidsovereenkomst"},
                            new DecafData{ Label = "verzoek in hoger beroep: toekenning van een hogere transitievergoeding", DecafDetails = { new DecafDetails { Label = "berekening hoogte van de transitievergoeding", Outcome = DecafOutcome.Positive} }},
                            new DecafData { Label = "bij beëindigingsdatum rekening houden met de opzegtermijn, zonder korting voor de doorlooptijd van de procedure (fictieve opzegtermijn)", DecafDetails = { new DecafDetails { Label = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt", Outcome = DecafOutcome.Negative} }}
                        },
                        LegalGrounds =
                        {
                            new DecafData { Label = "ontbinding arbeidsovereenkomst", Outcome = DecafOutcome.Positive, DecafDetails = {new DecafDetails { Label = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)", Outcome = DecafOutcome.Negative}}},
                            new DecafData { Label = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)", Outcome = DecafOutcome.Neutral, DecafDetails = {new DecafDetails { Label = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging", Outcome = DecafOutcome.Negative}}}
                        },
                        Particularities =
                        {
                            new DecafData {Label = "slapend dienstverband", Outcome = DecafOutcome.Neutral}
                        }
                    }}
                };
                return decafInformation;
            }
        }

        /// <summary>
        /// Gets the law conversion table response.
        /// </summary>
        /// <value>
        /// The law conversion table response.
        /// </value>
        private static LawConversionResponse LawConversionTableResponse
        {
            get
            {
                var response = new LawConversionResponse
                {
                    LawConversionText = "Transponeringstabel: Crisis- en herstelwet - Omgevingswet",
                    ToLawName = "Omgevingswet"
                };
                response.LawConversions.Add(new LawConversion
                {
                    FromLabel = "Art. 5.5a Chw",
                    ToLabel = "Art. 5",
                    FromUrl = "documents/53633773"
                });
                return response;
            }
        }

        /// <summary>
        /// Gets the custom filter search navigation details.
        /// </summary>
        /// <value>
        /// The custom filter search navigation details.
        /// </value>
        private static ICollection<CustomFilterSearchNavigation> CustomFilterSearchNavigationDetails =>
            new List<CustomFilterSearchNavigation>
            {
                new CustomFilterSearchNavigation
                {
                    Field = CustomNavigations.CustomFilters,
                    Id = 12,
                    Name = "Test custom filter",
                    SortingPriority = 1
                }
            };

        /// <summary>
        /// Gets the collection navigation filter details.
        /// </summary>
        /// <value>
        /// The collection navigation filter details.
        /// </value>
        private static ICollection<CollectionNavigationFilterDetail> CollectionNavigationFilterDetails =>
        new List<CollectionNavigationFilterDetail>
        {
            new CollectionNavigationFilterDetail
            {
                Id = 1,
                Field = CustomNavigations.CollectionFilter,
                Name = "Test bookshelf"
            }
        };

        /// <summary>
        /// Gets the NPS feedback campaign driver data.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign driver data.
        /// </value>
        private static ICollection<NpsFeedbackCampaignDriverData> NpsFeedbackCampaignDriverData => new List<NpsFeedbackCampaignDriverData>
        {
            new NpsFeedbackCampaignDriverData
            {
                Code = "ACTIVATION"
            },
            new NpsFeedbackCampaignDriverData
            {
                Code = "ACTIVATION_OTHERS",
                Remarks = "This is test"
            }
        };


        /// <summary>
        /// Gets the internal content search response.
        /// </summary>
        /// <returns>
        /// Returns Search response
        /// </returns>
        private static SearchResponse GetInternalContentSearchResponse()
        {
            var documents = GetInternalContentDocuments();
            var searchResponse = new SearchResponse { Count = documents.Count };
            searchResponse.Documents.AddRange(documents);
            return searchResponse;
        }

        /// <summary>
        /// Gets the internal content documents.
        /// </summary>
        /// <returns>
        /// Returns internal content documents
        /// </returns>
        private static ICollection<LI.Model.BusinessModel.SearchV2.Document> GetInternalContentDocuments()
        {
            return new List<LI.Model.BusinessModel.SearchV2.Document>
            {
                new LI.Model.BusinessModel.SearchV2.Document{ Id = "1", ResultDocumentType = ResultDocumentType.Default },
                new LI.Model.BusinessModel.SearchV2.Document{ Id = "2", ResultDocumentType = ResultDocumentType.Default }
            };
        }

        #endregion
    }
}
