using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Search;
using LI.Web.Controllers.Search;
using LI.Web.Core.General;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Search
{
    /// <summary>
    /// Comprehensive search controller test class
    /// </summary>
    [TestClass]
    public class ComprehensiveControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ComprehensiveController _target;

        /// <summary>
        /// The mock text search service proxy
        /// </summary>
        private ITextSearchServiceProxy _mockTextSearchServiceProxy;

        /// <summary>
        /// The mock source service proxy
        /// </summary>
        private ISourceServiceProxy _mockSourceServiceProxy;

        /// <summary>
        /// The mock law area service proxy
        /// </summary>
        private ILawAreaServiceProxy _mockLawAreaServiceProxy;

        /// <summary>
        /// The mock source type service proxy
        /// </summary>
        private ISourceTypeServiceProxy _mockSourceTypeServiceProxy;

        /// <summary>
        /// The mock publisher service proxy
        /// </summary>
        private IPublisherServiceProxy _mockPublisherServiceProxy;

        /// <summary>
        /// The mock alert service proxy
        /// </summary>
        private IAlertServiceProxy _mockAlertServiceProxy;

        /// <summary>
        /// The mock custom filter service proxy
        /// </summary>
        private ICustomFilterServiceProxy _mockCustomFilterServiceProxy;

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
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockTextSearchServiceProxy = MockRepository.GenerateMock<ITextSearchServiceProxy>();
            _mockSourceServiceProxy = MockRepository.GenerateMock<ISourceServiceProxy>();
            _mockLawAreaServiceProxy = MockRepository.GenerateMock<ILawAreaServiceProxy>();
            _mockSourceTypeServiceProxy = MockRepository.GenerateMock<ISourceTypeServiceProxy>();
            _mockPublisherServiceProxy = MockRepository.GenerateMock<IPublisherServiceProxy>();
            _mockAlertServiceProxy = MockRepository.GenerateMock<IAlertServiceProxy>();
            _mockCustomFilterServiceProxy = MockRepository.GenerateMock<ICustomFilterServiceProxy>();

            _target = new ComprehensiveController
            {
                TextSearchService = _mockTextSearchServiceProxy,
                SourceService = _mockSourceServiceProxy,
                LawAreaService = _mockLawAreaServiceProxy,
                SourceTypeService = _mockSourceTypeServiceProxy,
                PublisherService = _mockPublisherServiceProxy,
                AlertService = _mockAlertServiceProxy,
                WebsiteTourService = MockWebsiteTourServiceProxy,
                CustomFilterService = _mockCustomFilterServiceProxy
            };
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test Comprehensive controller index method
        /// Expectation: Result should match with expected. 
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange

            var request = new ComprehensiveSearchRequest
            {
                SearchText = "test",
                AuthorSearchText = "test",
                DateFilterEndValue = "28-05-2017",
                DateFilterStartValue = "28-05-2014",
                DateFilterOption = "EnactmentDate",
                TitleSearchText = "test"
            };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ComprehensiveSearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("test", viewModel.SearchText);
            Assert.AreEqual("test", viewModel.AuthorSearchText);
            Assert.AreEqual("28-05-2014", viewModel.DateFilterStartValue);
            Assert.AreEqual("28-05-2017", viewModel.DateFilterEndValue);
            Assert.AreEqual("EnactmentDate", viewModel.DateFilterField);
            Assert.IsNotNull(viewModel.NavigationLabels);
            Assert.IsTrue(viewModel.NavigationLabels.Count > 0);
        }

        /// <summary>
        /// Scenario: Test Index action when AdvancedSearch tour is auto-triggered.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithAutoLaunchAdvancedSearchPageTourTest()
        {
            //Arrange
            var request = new ComprehensiveSearchRequest();
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.AdvancedSearch)).Return(true).IgnoreArguments();
            SessionManager.UserId = 1;
            const bool expectedAutoLaunchAdvancedSearchPageTour = true;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedAutoLaunchAdvancedSearchPageTour, ((ComprehensiveSearchViewModel)actual.Model).AutoLaunchAdvancedSearchPageTour);
        }

        /// <summary>
        /// Scenario: Test Index action when Advanced Search tour is not auto-triggered.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithoutAutoLaunchAdvancedSearchPageTourTest()
        {
            //Arrange
            var request = new ComprehensiveSearchRequest();
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.AdvancedSearch)).Return(false).IgnoreArguments();
            SessionManager.UserId = 1;
            const bool expectedAutoLaunchAdvancedSearchPageTour = false;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedAutoLaunchAdvancedSearchPageTour, ((ComprehensiveSearchViewModel)actual.Model).AutoLaunchAdvancedSearchPageTour);
        }

        /// <summary>
        /// Scenario: Test Index action when WebSiteTourFeature is not enable.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithoutWebsiteTourFeatureAdvancedSearchTourTest()
        {
            //Arrange
            var request = new ComprehensiveSearchRequest();
            SessionManager.UserId = 1;
            const bool expectedAutoLaunchAdvancedSearchPageTour = false;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedAutoLaunchAdvancedSearchPageTour, ((ComprehensiveSearchViewModel)actual.Model).AutoLaunchAdvancedSearchPageTour);
        }

        /// <summary>
        /// Scenario: Test Index action when user stop tour in session.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithoutIsAutoLaunchAdvancedSearchTourCheckDoneTourTest()
        {
            //Arrange
            var request = new ComprehensiveSearchRequest();
            SessionManager.IsAutoLaunchAdvancedSearchTourCheckDone = true;
            SessionManager.UserId = 1;
            const bool expectedAutoLaunchAdvancedSearchPageTour = false;

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedAutoLaunchAdvancedSearchPageTour, ((ComprehensiveSearchViewModel)actual.Model).AutoLaunchAdvancedSearchPageTour);
        }

        /// <summary>
        /// Scenario: Test Comprehensive controller index method with null request
        /// Expectation: Result should be null. 
        /// </summary>
        [TestMethod]
        public void IndexNullTest()
        {
            //Act
            var actual = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ComprehensiveSearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(0, viewModel.AdvanceFilters.Count);
            Assert.AreEqual(0, viewModel.NavigationLabels.Count);
            Assert.AreEqual(false, viewModel.AutoLaunchAdvancedSearchPageTour);
        }

        /// <summary>
        /// Scenario: Test LoadNavigationFilter method
        /// Expectation: Filters should not be null. 
        /// </summary>
        [TestMethod]
        public void LoadNavigationFilterTest()
        {
            //Arrange
            var navigationGroups = new List<NavigationGroup>
            {
                new NavigationGroup
                {
                    Field = "Jurisdiction_HF",
                    NavigationItems = new List<NavigationItem>
                    {
                        new NavigationItem
                        {
                            Count = 7,
                            DisplayText = "Beschikking",
                            SortingPriority = 0,
                            Value = "2|010_Nederland|010_Rechtspraak|250_Beschikking"
                        }
                    }
                },
                new NavigationGroup
                {
                    Field = "IssuingInstitution_HF",
                    NavigationItems = new List<NavigationItem>
                    {
                        new NavigationItem
                        {
                            Count = 10,
                            DisplayText = "Centrale Nederlandse rechtscolleges",
                            SortingPriority = 0,
                            Value = "0|001_Centrale Nederlandse rechtscolleges"
                        }
                    }
                }
            };
            _mockTextSearchServiceProxy.Expect(x => x.GetNavigation(null)).Return(navigationGroups).IgnoreArguments();

            //Act
            var actual = _target.LoadNavigationFilter(new List<string> { "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak" });

            //Assert
            Assert.IsNotNull(actual);
            var navigationGroupsResponse = actual.GetObject<List<NavigationGroup>>("searchresult");
            Assert.IsNotNull(navigationGroupsResponse);
            Assert.AreEqual("Jurisdiction_HF", navigationGroupsResponse.ElementAt(0).Field);
            Assert.AreEqual("IssuingInstitution_HF", navigationGroupsResponse.ElementAt(1).Field);
            Assert.AreEqual(10, navigationGroupsResponse.ElementAt(1).NavigationItems.ElementAt(0).Count);
            Assert.AreEqual("Centrale Nederlandse rechtscolleges", navigationGroupsResponse.ElementAt(1).NavigationItems.ElementAt(0).DisplayText);
            Assert.AreEqual("0|001_Centrale Nederlandse rechtscolleges", navigationGroupsResponse.ElementAt(1).NavigationItems.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test LoadSources method 
        /// Expectation: Sources should not be null and matched with expected. 
        /// </summary>
        [TestMethod]
        public void LoadSourcesTest()
        {
            //Arrange
            var request = new AdvanceSearchSourceRequest { DisplayMode = SourceSelectionDisplayMode.Title };
            var sources = new SourceResponse
            {
                Sources = new List<SourceItem>
                {
                    new SourceItem { DisplayCode = "Aandeelhoudersovereenkomsten", Id = 1 , Title = "Aandeelhoudersovereenkomsten"},
                    new SourceItem { DisplayCode = "Aankoop van een tweede woning", Id = 2 , Title = "Aankoop van een tweede woning"},
                    new SourceItem { DisplayCode = "Bankgarantie", Id = 3 , Title = "Bankgarantie"}
                }
            };
            _mockSourceServiceProxy.Expect(x => x.GetSources(null)).Return(sources).IgnoreArguments();

            //Act
            var actual = _target.LoadSources(request);

            //Assert
            Assert.IsNotNull(actual);
            var sourceNavigationModel = actual.GetObject<SourceNavigationViewModel>("response");
            Assert.IsNotNull(sourceNavigationModel);
            Assert.IsNotNull(sourceNavigationModel.Alphabets);
            Assert.AreEqual("A", sourceNavigationModel.Alphabets.ElementAt(0).Name);
            Assert.AreEqual("Aandeelhoudersovereenkomsten", sourceNavigationModel.Alphabets.ElementAt(0).Sources.ElementAt(0).DisplayCode);
            Assert.AreEqual("B", sourceNavigationModel.Alphabets.ElementAt(1).Name);
            Assert.AreEqual("Bankgarantie", sourceNavigationModel.Alphabets.ElementAt(1).Sources.ElementAt(0).DisplayCode);
        }

        /// <summary>
        /// Scenario: Test LoadSources method when law areas selected
        /// Expectation: Law areas should not be null and matched with expected. 
        /// </summary>
        [TestMethod]
        public void LoadLawAreasTest()
        {
            //Arrange
            var request = new AdvanceSearchSourceRequest { DisplayMode = SourceSelectionDisplayMode.OnlyLawArea };
            var sources = new SourceCategoryResponse
            {
                Navigation = new List<NavigationItem>
                {
                    new NavigationItem
                    {
                        Count = 10,
                        DisplayText = "Algemeen",
                        SortingPriority = 0,
                        Value = "Algemeen"
                    },
                    new NavigationItem
                    {
                        Count = 20,
                        DisplayText = "Arbeids/Sociaal Recht (o.m. BW 7.10)",
                        SortingPriority = 1,
                        Value = "Arbeids/Sociaal Recht (o.m. BW 7.10)"
                    },
                    new NavigationItem
                    {
                        Count = 30,
                        DisplayText = "Bouwrecht",
                        SortingPriority = 2,
                        Value = "Bouwrecht"
                    }
                }
            };
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas(null)).Return(sources).IgnoreArguments();

            //Act
            var actual = _target.LoadSources(request);

            //Assert
            Assert.IsNotNull(actual);
            var sourceNavigationModel = actual.GetObject<SourceCategoryResponse>("response");
            Assert.IsNotNull(sourceNavigationModel);
            Assert.IsNotNull(sourceNavigationModel.Navigation);
            Assert.AreEqual("Algemeen", sourceNavigationModel.Navigation.ElementAt(0).DisplayText);
            Assert.AreEqual(0, sourceNavigationModel.Navigation.ElementAt(0).SortingPriority);
            Assert.AreEqual(10, sourceNavigationModel.Navigation.ElementAt(0).Count);
            Assert.AreEqual("Bouwrecht", sourceNavigationModel.Navigation.ElementAt(2).DisplayText);
        }

        /// <summary>
        /// Scenario: Test LoadSources method when source types selected
        /// Expectation: Source types should not be null and matched with expected. 
        /// </summary>
        [TestMethod]
        public void LoadSourceTypesTest()
        {
            //Arrange
            var request = new AdvanceSearchSourceRequest { DisplayMode = SourceSelectionDisplayMode.OnlyPubType };
            var sources = new SourceCategoryResponse
            {
                Navigation = new List<NavigationItem>
                {
                    new NavigationItem
                    {
                        Count = 10,
                        DisplayText = "Tijdschriften",
                        SortingPriority = 1,
                        Value = "0|200_Tijdschriften"
                    },
                    new NavigationItem
                    {
                        Count = 20,
                        DisplayText = "Boeken",
                        SortingPriority = 2,
                        Value = "0|550_Boeken"
                    }
                }
            };
            _mockSourceTypeServiceProxy.Expect(x => x.GetSourceTypes(null)).Return(sources).IgnoreArguments();

            //Act
            var actual = _target.LoadSources(request);

            //Assert
            Assert.IsNotNull(actual);
            var sourceNavigationModel = actual.GetObject<SourceCategoryResponse>("response");
            Assert.IsNotNull(sourceNavigationModel);
            Assert.IsNotNull(sourceNavigationModel.Navigation);
            Assert.AreEqual("Tijdschriften", sourceNavigationModel.Navigation.ElementAt(0).DisplayText);
            Assert.AreEqual("0|200_Tijdschriften", sourceNavigationModel.Navigation.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test LoadSources method when publishers selected
        /// Expectation: Publishers should not be null and match with expected.
        /// </summary>
        [TestMethod]
        public void LoadPublishersTest()
        {
            //Arrange
            var request = new AdvanceSearchSourceRequest { DisplayMode = SourceSelectionDisplayMode.OnlyPublisher };
            var publishers = new SourceCategoryResponse
            {
                Navigation = new List<NavigationItem>
                {
                    new NavigationItem
                    {
                        Count = 10,
                        DisplayText = "Berghauser Pont",
                        SortingPriority = 0,
                        Value = "Berghauser Pont"
                    },
                    new NavigationItem
                    {
                        Count = 20,
                        DisplayText = "Berkeley Bridge",
                        SortingPriority = 1,
                        Value = "Berkeley Bridge"
                    },
                    new NavigationItem
                    {
                        Count =30,
                        DisplayText = "BJu",
                        SortingPriority = 2,
                        Value = "BJu"
                    }
                }
            };
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(null)).Return(publishers).IgnoreArguments();

            //Act
            var actual = _target.LoadSources(request);

            //Assert
            Assert.IsNotNull(actual);
            var sourceNavigationModel = actual.GetObject<SourceCategoryResponse>("response");
            Assert.IsNotNull(sourceNavigationModel);
            Assert.IsNotNull(sourceNavigationModel.Navigation);
            Assert.AreEqual("Berghauser Pont", sourceNavigationModel.Navigation.ElementAt(0).DisplayText);
            Assert.AreEqual("Berghauser Pont", sourceNavigationModel.Navigation.ElementAt(0).Value);
            Assert.AreEqual(0, sourceNavigationModel.Navigation.ElementAt(0).SortingPriority);
            Assert.AreEqual(10, sourceNavigationModel.Navigation.ElementAt(0).Count);
            Assert.AreEqual("BJu", sourceNavigationModel.Navigation.ElementAt(2).DisplayText);
            Assert.AreEqual("BJu", sourceNavigationModel.Navigation.ElementAt(2).Value);
        }

        /// <summary>
        /// Scenario: Test LoadSources method when reference selected
        /// Expectation: References should not be null and matched with expected. 
        /// </summary>
        [TestMethod]
        public void LoadReferenceBooksTest()
        {
            //Arrange
            var request = new AdvanceSearchSourceRequest { DisplayMode = SourceSelectionDisplayMode.Naslagwerken };
            var references = new SourceResponse
            {
                Sources = new List<SourceItem>
                {
                    new SourceItem { DisplayCode = "Aangaan samenleving", Id = 1 , Title = "Aangaan samenleving"},
                    new SourceItem { DisplayCode = "Asser (ad) Algemeen deel*", Id = 2 , Title = "Asser (ad) Algemeen deel*"},
                    new SourceItem { DisplayCode = "ABkort (PDF)", Id = 3 , Title = "ABkort (PDF)"}
                }
            };
            _mockSourceServiceProxy.Expect(x => x.GetReferenceBooks(null)).Return(references).IgnoreArguments();

            //Act
            var actual = _target.LoadSources(request);

            //Assert
            Assert.IsNotNull(actual);
            var sourceNavigationModel = actual.GetObject<SourceNavigationViewModel>("response");
            Assert.IsNotNull(sourceNavigationModel);
            Assert.IsNotNull(sourceNavigationModel.Sources);
            Assert.AreEqual(1, sourceNavigationModel.Sources.ElementAt(0).Id);
            Assert.AreEqual("Aangaan samenleving", sourceNavigationModel.Sources.ElementAt(0).DisplayCode);
            Assert.AreEqual("ABkort (PDF)", sourceNavigationModel.Sources.ElementAt(2).DisplayCode);
        }

        /// <summary>
        /// Scenario: Test LoadSources method when filter is selected
        /// Expectation: Sources should not be null and matched with expected. 
        /// </summary>
        [TestMethod]
        public void LoadSelectedSourcesTest()
        {
            //Arrange
            var request = new AdvanceSearchSourceRequest { DisplayMode = SourceSelectionDisplayMode.OnlyPubType, GroupFilter = "0|550_Boeken" };
            var sources = new SourceResponse
            {
                Sources = new List<SourceItem>
                {
                    new SourceItem { DisplayCode = "50 vragen over erfpacht", Id = 1 , Title = "50 vragen over erfpacht"},
                    new SourceItem { DisplayCode = "50 vragen over privacy", Id = 2 , Title = "50 vragen over privacy"},
                    new SourceItem { DisplayCode = "â€™k Moet eerlijk zeggen", Id = 3 , Title = "â€™k Moet eerlijk zeggen"}
                }
            };
            _mockSourceServiceProxy.Expect(x => x.GetSources(null)).Return(sources).IgnoreArguments();

            //Act
            var actual = _target.LoadSources(request);

            //Assert
            Assert.IsNotNull(actual);
            var sourceNavigationModel = actual.GetObject<SourceNavigationViewModel>("response");
            Assert.IsNotNull(sourceNavigationModel);
            Assert.IsNotNull(sourceNavigationModel.Sources);
            Assert.AreEqual(3, sourceNavigationModel.Sources.ElementAt(2).Id);
            Assert.AreEqual("â€™k Moet eerlijk zeggen", sourceNavigationModel.Sources.ElementAt(2).DisplayCode);
            Assert.AreEqual("â€™k Moet eerlijk zeggen", sourceNavigationModel.Sources.ElementAt(2).Title);
        }

        /// <summary>
        /// Scenario: Test ComprehensiveSearch method
        /// Expectation: Result should be valid url to search. 
        /// </summary>
        [TestMethod]
        public void ComprehensiveSearchTest()
        {
            //Arrange
            var request = new ComprehensiveSearchViewModel
            {
                SearchText = "test",
                AuthorSearchText = "test",
                DateFilterEndValue = "28-05-2017",
                DateFilterStartValue = "28-05-2014",
                TitleSearchText = "test"
            };
            request.AdvanceFilters.AddRange(new List<AdvanceFilterViewModel> { new AdvanceFilterViewModel() });
            request.AdvanceFilters.ElementAt(0).Filters.AddRange(new List<string> { "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak" });

            //Act
            var actual = _target.ComprehensiveSearch(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var searchUrl = actual.GetObject<string>("response");
            Assert.AreEqual("/search?q=test&q.title=test&q.author=test", searchUrl);
        }

        /// <summary>
        /// Scenario: Test ComprehensiveSearch method for failure
        /// Expectation: Result should be validation message. 
        /// </summary>
        [TestMethod]
        public void ComprehensiveSearchFailureTest()
        {
            //Arrange
            var request = new ComprehensiveSearchViewModel
            {
                SearchText = "test",
                AuthorSearchText = "A",
                DateFilterEndValue = "28-05-2017",
                DateFilterStartValue = "28-05-2014",
                TitleSearchText = "test"
            };

            //Act
            var actual = _target.ComprehensiveSearch(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual("Author name text should be atleast two character long.", actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Users enters valid data when making alert from advance search
        /// Expectation: Response should not contains any message and isValid should be true
        /// </summary>
        [TestMethod]
        public void ValidateComprehensiveSearchOnValidRequestDataTest()
        {
            //Arrange
            var request = new ComprehensiveSearchViewModel
            {
                SearchText = "",
                AuthorSearchText = "",
                DateFilterStartValue = "28-10-2014",
                DateFilterEndValue = "28-10-2017",
                TitleSearchText = "test"
            };

            //Act
            var actual = _target.ValidateComprehensiveSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.GetObject<bool>("isValid"));
            Assert.AreSame(string.Empty, actual.GetObject<string>("message"));
        }

        /// <summary>
        /// Scenario: Users enters date in invalid format when making alert from advance search
        /// Expectation: Response should have validation message in message and isValid should be false
        /// </summary>
        [TestMethod]
        public void ValidateComprehensiveSearchOnInvalidDateFormatTest()
        {
            //Arrange
            var request = new ComprehensiveSearchViewModel
            {
                SearchText = "",
                AuthorSearchText = "",
                DateFilterField = "Publication Date",
                DateFilterStartValue = "13-13-2013",
                DateFilterEndValue = "13-13-2013",
                TitleSearchText = "test"
            };

            //Act
            var actual = _target.ValidateComprehensiveSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("isValid"));
            Assert.AreEqual("Date is not in proper format. Please enter date in proper format", actual.GetObject<string>("message"));
        }

        /// <summary>
        /// Scenario: Users enters date range when making alert from advance search
        /// Expectation: Response should have validation message in message and isValid should be false
        /// </summary>
        [TestMethod]
        public void ValidateComprehensiveSearchOnInvalidDateRangeSelectionTest()
        {
            //Arrange
            var request = new ComprehensiveSearchViewModel
            {
                SearchText = "",
                AuthorSearchText = "",
                DateFilterField = "Publication Date",
                DateFilterStartValue = "13-10-2021",
                DateFilterEndValue = "13-10-2012",
                TitleSearchText = "test"
            };

            //Act
            var actual = _target.ValidateComprehensiveSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("isValid"));
            Assert.AreEqual("The entered date selection is not valid.", actual.GetObject<string>("message"));
        }

        /// <summary>
        /// Scenario: Test GetFilter method for law area
        /// Expectation: Result should be match with filter
        /// </summary>
        [TestMethod]
        public void GetFilterTest()
        {
            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("GetFilter", new object[] { SourceSelectionDisplayMode.LawArea }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(SearchIndex.LawArea, actual);
        }

        /// <summary>
        /// Scenario: Test GetFilter method for publication type
        /// Expectation: Result should be match with filter
        /// </summary>
        [TestMethod]
        public void GetFilterForPublicationTypeTest()
        {
            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("GetFilter", new object[] { SourceSelectionDisplayMode.PubType }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(SearchIndex.SourceHf, actual);
        }

        /// <summary>
        /// Scenario: Test GetFilter method for publisher
        /// Expectation: Result should be match with filter
        /// </summary>
        [TestMethod]
        public void GetFilterForPublisherTest()
        {
            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("GetFilter", new object[] { SourceSelectionDisplayMode.Publisher }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(SearchIndex.Publisher, actual);
        }

        /// <summary>
        /// Scenario: Test Comprehensive controller index method for edit alert
        /// Expectation: Result should match with expected. 
        /// </summary>
        [TestMethod]
        public void IndexForEditAlertTest()
        {
            //Arrange
            var request = new ComprehensiveSearchRequest
            {
                AlertId = 1
            };
            var searchProfileData = new SearchProfileDetail
            {
                SearchText = "recht",
                TitleText = "recht",
                AuthorText = "Test",
                DateFilterOption = "PublicationDate",
                DateFilterStartValue = "01-05-2012",
                DateFilterEndValue = "01-05-2017",
                ComprehensiveSearchBreadcrumb = "[{\"Filters\":[\"Jurisdiction_HF:1|011_Lokaal|030_Officiële publicaties\",\"Topic:Bestuur (Gemeenten)\"]},{\"Filters\":[\"Source_HF:0|200_Tijdschriften\",\"Jurisdiction_HF:1|010_Nederland|050_Alternatieve geschiloplossing\",\"IssuingInstitution_HF:0|008_Tuchtrecht\"]}]",
                IsBooleanWildcardSearch = true
            };
            _mockAlertServiceProxy.Expect(x => x.GetAlertSearchProfileDetails(1, 1)).Return(searchProfileData).IgnoreArguments();

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ComprehensiveSearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("recht", viewModel.SearchText);
            Assert.AreEqual("Test", viewModel.AuthorSearchText);
            Assert.AreEqual("01-05-2012", viewModel.DateFilterStartValue);
            Assert.AreEqual("01-05-2017", viewModel.DateFilterEndValue);
            Assert.AreEqual("PublicationDate", viewModel.DateFilterField);
            Assert.IsTrue(viewModel.IsBooleanWildcardSearch);
            Assert.IsNotNull(viewModel.NavigationLabels);
            Assert.IsTrue(viewModel.NavigationLabels.Count > 0);
            Assert.IsTrue(viewModel.AdvanceFilters.Count > 0);
            Assert.AreEqual("Jurisdiction_HF:1|011_Lokaal|030_Officiële publicaties", viewModel.AdvanceFilters.ElementAt(0).Filters.ElementAt(0));
        }

        /// <summary>
        /// Scenario: User type invalid characters some words to get relevant authors.
        /// Expectation: related search authors will display. 
        /// </summary>
        [TestMethod]
        public void GetAuthorsWithSearchResultWithInvalidInputTest()
        {
            //Arrange            
            const string query = "<  >";

            //Act
            var actual = _target.GetAuthors(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var authorAutocomplete = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(authorAutocomplete);
            Assert.AreEqual(query, authorAutocomplete.Query);
            Assert.IsNotNull(authorAutocomplete.Suggestions);
            Assert.IsTrue(authorAutocomplete.Suggestions.Count == 0);
        }

        /// <summary>
        /// Scenario: User type some words to get relevant authors.
        /// Expectation: related search authors will display. 
        /// </summary>
        [TestMethod]
        public void GetAuthorsWithSearchResultTest()
        {
            //Arrange
            _mockTextSearchServiceProxy.Expect(x => x.GetAutoCompleteAuthors(null)).IgnoreArguments().Return(AutoCompleteAuthorSuggestions);
            const string query = "kl";

            //Act
            var actual = _target.GetAuthors(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var authorAutocomplete = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(authorAutocomplete);
            Assert.AreEqual(query, authorAutocomplete.Query);
            Assert.IsNotNull(authorAutocomplete.Suggestions);
            CollectionAssert.AreEqual(AutoCompleteAuthorSuggestions.ToArray(), authorAutocomplete.Suggestions.Select(x => x.Data).ToArray());
        }

        /// <summary>
        /// Scenario: Loads custom filter profile data.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterProfileDataTest()
        {
            //Arrange
            SessionManager.UserId = 229;
            _mockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterProfileData(1, 229)).Return(CustomFilterProfileData());

            //Act
            var actual = _target.LoadCustomFilterProfileData(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            var model = actual.GetObject<CustomFilterProfile>("customFilterProfile");
            Assert.IsNotNull(model);
            Assert.AreEqual("Custom filter", model.Name);
            Assert.AreEqual(ResponseStatus.Success, model.Status);
        }

        /// <summary>
        /// Scenario: Loads custom filter profile with no data found.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterProfileNotFoundTest()
        {
            //Arrange
            SessionManager.UserId = 229;
            _mockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterProfileData(1, 229)).Return(CustomFilterProfileNotFound);

            //Act
            var actual = _target.LoadCustomFilterProfileData(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            var message = actual.GetObject<string>("noaccess");
            Assert.IsNotNull(message);
        }

        /// <summary>
        /// Scenario: Loads custom filter profile with no access data.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterProfileNotAccessTest()
        {
            //Arrange
            SessionManager.UserId = 229;
            _mockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterProfileData(1, 229)).Return(CustomFilterProfileNotAccess);

            //Act
            var actual = _target.LoadCustomFilterProfileData(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            var message = actual.GetObject<string>("noaccess");
            Assert.IsNotNull(message);
        }

        /// <summary>
        /// Scenario: Loads custom filter profile data with null user id.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterProfileNullTest()
        {
            //Act
            var actual = _target.LoadCustomFilterProfileData(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Updates custom filter profile data test.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void UpdateCustomFilterProfileDataTest()
        {
            //Arrange
            var profileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
            var textFilterData = new TextFilter
            {
                IsExtendedSearch = false,
                SearchText = "poging",
                ThesaurusOption = "MET_THESAURUS"
            };
            var customFilterRequestData = new CustomFilterRequest
            {
                Id = 1,
                UserId = SessionManager.UserId ?? 0,
                ProfileData = profileData
            };
            customFilterRequestData.TextFilterData.Add(textFilterData);
            _mockCustomFilterServiceProxy.Expect(x => x.UpdateCustomFilterProfileData(customFilterRequestData)).Return(ResponseStatus.Success);

            //Act
            var actual = _target.UpdateCustomFilterProfileData(1, profileData, new List<TextFilter>{textFilterData});

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Updates custom filter profile data with no access test.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void UpdateCustomFilterProfileDataNoAccessTest()
        {
            //Arrange
            var profileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]";
            var textFilterData = new TextFilter
            {
                IsExtendedSearch = false,
                SearchText = "poging",
                ThesaurusOption = "MET_THESAURUS"
            };
            var customFilterRequestData = new CustomFilterRequest
            {
                Id = 1,
                UserId = SessionManager.UserId ?? 0,
                ProfileData = profileData
            };
            customFilterRequestData.TextFilterData.Add(textFilterData);
            _mockCustomFilterServiceProxy.Expect(x => x.UpdateCustomFilterProfileData(customFilterRequestData)).IgnoreArguments().Return(ResponseStatus.NoAccess);

            //Act
            var actual = _target.UpdateCustomFilterProfileData(1, profileData, new List<TextFilter> { textFilterData });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            var message = actual.GetObject<string>("noaccess");
            Assert.IsNotNull(message);
        }

        /// <summary>
        /// Scenario: Validates pre selection criteria test.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void ValidatePreSelectionCriteriaTest()
        {
            //Act
            var actual = _target.ValidatePreSelectionCriteria("AB");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Validates pre selection criteria with null search text test.
        /// Expectation: Result should be as expected. 
        /// </summary>
        [TestMethod]
        public void ValidatePreSelectionCriteriaNullSearchTextTest()
        {
            //Act
            var actual = _target.ValidatePreSelectionCriteria(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the autocomplete author suggestions.
        /// </summary>
        /// <value>
        /// The autocomplete author suggestions.
        /// </value>
        private static ICollection<string> AutoCompleteAuthorSuggestions => new List<string> { "Klaassen, C.J.M.", "Klomp, R.J.Q.", "Kleijn, X.", "Kleijn, W.M.", "Kloosterhuis, H.T.M.", "Kloosterman, A.M.", "Kluiver de, H.J.", "Klinkert-Cino, J.A.M.", "Driessen-Kleijn, J.I.", "Kloostra, J." };

        /// <summary>
        /// Customs the filter profile data.
        /// </summary>
        /// <returns>
        /// Returns Custom filter profile
        /// </returns>
        private static CustomFilterProfile CustomFilterProfileData()
        {
            var textFilterData = new TextFilter
            {
                IsExtendedSearch = false,
                SearchText = "poging",
                ThesaurusOption = "MET_THESAURUS"
            };
            var customFilterProfile = new CustomFilterProfile
            {
                Name = "Custom filter",
                ProfileDataFromNewSearch = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]",
                Status = ResponseStatus.Success
            };
            customFilterProfile.TextFilterData.Add(textFilterData);
            return customFilterProfile;
        }

        /// <summary>
        /// Gets the custom filter profile not found.
        /// </summary>
        /// <value>
        /// The custom filter profile not found.
        /// </value>
        private static CustomFilterProfile CustomFilterProfileNotFound => new CustomFilterProfile
        {
            Status = ResponseStatus.NotFound
        };

        /// <summary>
        /// Gets the custom filter profile not access.
        /// </summary>
        /// <value>
        /// The custom filter profile not access.
        /// </value>
        private static CustomFilterProfile CustomFilterProfileNotAccess => new CustomFilterProfile
        {
            Status = ResponseStatus.NoAccess
        };

        #endregion

    }
}