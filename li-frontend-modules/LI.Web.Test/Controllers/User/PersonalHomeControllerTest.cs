using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Source;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.PersonalHomepage;
using LI.Web.Controllers.User;
using LI.Web.Core.Features;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.User
{
    /// <summary>
    /// Test class for PersonalHome controller 
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class PersonalHomeControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private PersonalHomeController _target;

        /// <summary>
        /// The mock custom filter widget manager service proxy
        /// </summary>
        private ICustomFilterWidgetManagerServiceProxy _mockCustomFilterWidgetManagerServiceProxy;

        /// <summary>
        /// The mock feature
        /// </summary>
        private IFeature _mockFeature;

        /// <summary>
        /// The mock tour feature
        /// </summary>
        private IFeature _mockTourFeature;

        /// <summary>
        /// The mock homepage widget position service proxy
        /// </summary>
        private IHomepageWidgetPositionServiceProxy _mockHomepageWidgetPositionServiceProxy;

        /// <summary>
        /// The mock custom link service proxy
        /// </summary>
        private ICustomLinkServiceProxy _mockCustomLinkServiceProxy;

        /// <summary>
        /// The mock website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _mockWebsiteTourServiceProxy;

        /// <summary>
        /// The mock homepage knowhow service proxy
        /// </summary>
        private IHomepageKnowhowServiceProxy _mockHomepageKnowhowServiceProxy;

        /// <summary>
        /// The mock recently opened documents provider service proxy
        /// </summary>
        private IRecentlyOpenedDocumentsProviderServiceProxy _mockRecentlyOpenedDocumentsProviderServiceProxy;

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
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockRecentlyOpenedDocumentsProviderServiceProxy = MockRepository.GenerateMock<IRecentlyOpenedDocumentsProviderServiceProxy>();
            _mockCustomFilterWidgetManagerServiceProxy = MockRepository.GenerateMock<ICustomFilterWidgetManagerServiceProxy>();
            _mockFeature = MockRepository.GenerateMock<IFeature>();
            _mockHomepageWidgetPositionServiceProxy = MockRepository.GenerateMock<IHomepageWidgetPositionServiceProxy>();
            _mockCustomLinkServiceProxy = MockRepository.GenerateMock<ICustomLinkServiceProxy>();
            _mockWebsiteTourServiceProxy = MockRepository.GenerateMock<IWebsiteTourServiceProxy>();
            _mockTourFeature = MockRepository.GenerateMock<IFeature>();
            _mockHomepageKnowhowServiceProxy = MockRepository.GenerateMock<IHomepageKnowhowServiceProxy>();
            _target = new PersonalHomeController
            {
                NewsService = MockHomepageNewsServiceProxy,
                DossierService = MockDossierServiceProxy,
                HomepageSourceService = MockHomepageSourceServiceProxy,
                LoggingService = MockLoggingServiceProxy,
                RssService = MockRssServiceProxy,
                AwarenessService = MockAwarenessServiceProxy,
                SuggestionService = MockSuggestionServiceProxy,
                UserPreferencesServiceProxy = MockUserPreferencesServiceProxy,
                CustomFilterWidgetManagerService = _mockCustomFilterWidgetManagerServiceProxy,
                HomepageWidgetPositionServiceProxy = _mockHomepageWidgetPositionServiceProxy,
                CustomLinkService = _mockCustomLinkServiceProxy,
                WebsiteTourService = _mockWebsiteTourServiceProxy,
                HomepageKnowhowServiceProxy = _mockHomepageKnowhowServiceProxy,
                HomepageLibraryCatalogService = MockHomepageLibraryCatalogServiceProxy,
                RecentlyOpenedDocumentsProviderService = _mockRecentlyOpenedDocumentsProviderServiceProxy
            };
            PersonalHomepageHelper.SourceService = MockSearchSourceServiceProxy;
            PersonalHomepageHelper.LawAreaService = MockLawAreaServiceProxy;
            PersonalHomepageHelper.PublisherService = MockPublisherServiceProxy;
            PersonalHomepageHelper.SourceTypeService = MockSourceTypeServiceProxy;
            CommonFunction.JustiBot = MockFeature;
            _mockFeature.Expect(x => x.IsEnable()).Return(false);
            _mockTourFeature.Expect(x => x.IsEnable()).Return(true);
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

        #region Test Data

        /// <summary>
        /// Gets the add dossier to homepage response.
        /// </summary>
        /// <value>
        /// The add dossier to homepage response.
        /// </value>
        public static AddDossierToHomepageResponse AddDossierToHomepageResponse
        {
            get
            {
                var response = new AddDossierToHomepageResponse
                {
                    Status = ResponseStatus.Success
                };
                response.AddToHomepageDossierListResponse.AddRange(DossierInfo);
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage dossier response.
        /// </summary>
        /// <value>
        /// The homepage dossier response.
        /// </value>
        private static HomepageDossierResponse HomepageDossierResponse
        {
            get
            {
                var response = new HomepageDossierResponse();
                response.PinnedDossiers.AddRange(HomepagePinnedData);
                response.UnpinnedDossiers.AddRange(HomepageUnpinnedData);
                return response;
            }
        }


        /// <summary>
        /// Gets the homepage dossier pinned data.
        /// </summary>
        /// <value>
        /// The homepage dossier pinned data.
        /// </value>
        private static HomepageDossierResponse HomepageDossierPinnedData
        {
            get
            {
                var response = new HomepageDossierResponse();
                response.PinnedDossiers.AddRange(HomepagePinnedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage dossier unpinned data.
        /// </summary>
        /// <value>
        /// The homepage dossier unpinned data.
        /// </value>
        private static HomepageDossierResponse HomepageDossierUnpinnedData
        {
            get
            {
                var response = new HomepageDossierResponse();
                response.UnpinnedDossiers.AddRange(HomepageUnpinnedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage pinned data.
        /// </summary>
        /// <value>
        /// The homepage pinned data.
        /// </value>
        public static ICollection<HomepageDossierListResponse> HomepagePinnedData
        {
            get
            {
                var pinnedData = new List<HomepageDossierListResponse>
                {
                    new HomepageDossierListResponse
                    {
                        DossierId = 838,
                        SubDossierId = null,
                        DossierNote = "recht note",
                        Name = "My dossier1",
                        HomepageDossierId = 212,
                        DossierType = "2502",
                        LastModifiedDate = Convert.ToDateTime("2015-03-20", CultureInfo.InvariantCulture),
                        NewDocumentCount = 0
                    },
                    new HomepageDossierListResponse
                    {
                        DossierId = 555,
                        SubDossierId = null,
                        DossierNote = "test note",
                        Name = "My dossier5",
                        HomepageDossierId = 32,
                        DossierType = "2504",
                        LastModifiedDate = Convert.ToDateTime("2016-03-20", CultureInfo.InvariantCulture),
                        NewDocumentCount = 0
                    }
                };
                return pinnedData;
            }
        }

        /// <summary>
        /// Gets the homepage unpinned data.
        /// </summary>
        /// <value>
        /// The homepage unpinned data.
        /// </value>
        public static ICollection<HomepageDossierListResponse> HomepageUnpinnedData
        {
            get
            {
                var unpinnedData = new List<HomepageDossierListResponse>();
                var dossierUnpinnedData = new HomepageDossierListResponse
                {
                    DossierId = 8318,
                    SubDossierId = null,
                    DossierNote = "law note",
                    Name = "My dossier2",
                    HomepageDossierId = 3625,
                    DossierType = "2501",
                    LastModifiedDate = Convert.ToDateTime("2015-03-20", CultureInfo.InvariantCulture),
                    NewDocumentCount = 0
                };
                unpinnedData.Add(dossierUnpinnedData);
                return unpinnedData;
            }
        }
        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <value>
        /// The dossier information.
        /// </value>
        public static ICollection<AddToHomepageDossierListResponse> DossierInfo
        {
            get
            {
                var dossierInfo = new List<AddToHomepageDossierListResponse>();
                var dossierResponse = new AddToHomepageDossierListResponse
                {
                    DossierId = 838,
                    Name = "My dossier"
                };
                dossierResponse.HomepageDossierList.AddRange(HomepageSubDossierList);
                dossierInfo.Add(dossierResponse);
                return dossierInfo;
            }
        }

        /// <summary>
        /// Gets the homepage sub dossier list.
        /// </summary>
        /// <value>
        /// The homepage sub dossier list.
        /// </value>
        public static ICollection<AddToHomepageDossierListResponse> HomepageSubDossierList
        {
            get
            {
                var dossierList = new List<AddToHomepageDossierListResponse>();
                var subDossier = new AddToHomepageDossierListResponse
                {
                    SubDossierId = 146,
                    DossierDocId = 48778,
                    Name = "Sub Dossier",
                    DossierId = 838
                };
                dossierList.Add(subDossier);
                return dossierList;
            }
        }

        /// <summary>
        /// Gets the awareness information.
        /// </summary>
        /// <value>
        /// The awareness information.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static IDictionary<string, ICollection<string>> AwarenessInfo
        {
            get
            {
                var alertInfo = new Dictionary<string, ICollection<string>>
                    {
                        {AlertSearchInformation.SearchType, AlertInfoForSearchType},
                        {AlertSearchInformation.SearchFor, AlertInfoForSearchFor},
                        {AlertSearchInformation.Filters, AlertInfoForFilters}
                    };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the awareness information for sources.
        /// </summary>
        /// <value>
        /// The awareness information for sources.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static IDictionary<string, ICollection<string>> AwarenessInfoForSources
        {
            get
            {
                var alertInfo = new Dictionary<string, ICollection<string>>
                    {
                        {AlertSearchInformation.Sources,AlertInfoSources}
                    };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the awareness information for dossier.
        /// </summary>
        /// <value>
        /// The awareness information for dossier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static IDictionary<string, ICollection<string>> AwarenessInfoForDossier
        {
            get
            {
                var alertInfo = new Dictionary<string, ICollection<string>>
                    {
                        {AlertSearchInformation.Dossier,AlertInfoForDossier}
                    };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the main filters with single entry.
        /// </summary>
        /// <value>
        /// The main filters with single entry.
        /// </value>
        public static ICollection<string> MainFiltersWithSingleEntry
        {
            get
            {
                var filterList = new List<string>
                    {
                        "Recht",
                    };
                return filterList;
            }
        }

        /// <summary>
        /// Gets the advance preselection filter with show filter with option text.
        /// </summary>
        /// <value>
        /// The advance preselection filter with show filter with option text.
        /// </value>
        public static ICollection<CustomFilterPreviewMetadata> AdvancePreSelectionFilterWithShowFilterWithOptionText
        {
            get
            {
                var advancePreSelectionFilters = new List<CustomFilterPreviewMetadata>();
                var preselectionFilter = new CustomFilterPreviewMetadata
                {
                    ShowFilterWithOptionText = true,
                    Value = "recht 01-01-2000"
                };
                advancePreSelectionFilters.Add(preselectionFilter);
                return advancePreSelectionFilters;
            }
        }

        /// <summary>
        /// Gets the advance preselection filter.
        /// </summary>
        /// <value>
        /// The advance preselection filter.
        /// </value>
        public static ICollection<CustomFilterPreviewMetadata> AdvancePreSelectionFilter
        {
            get
            {
                var advancePreSelectionFilters = new List<CustomFilterPreviewMetadata>();
                var preselectionFilter = new CustomFilterPreviewMetadata
                {
                    ShowFilterWithOptionText = false,
                    Value = "legal"
                };
                advancePreSelectionFilters.Add(preselectionFilter);
                return advancePreSelectionFilters;
            }
        }

        /// <summary>
        /// Gets the alert information for dossier.
        /// </summary>
        /// <value>
        /// The alert information for dossier.
        /// </value>
        public static ICollection<string> AlertInfoForDossier
        {
            get
            {
                var dossier = new List<string>
                    {
                        "Test Dossier"
                    };
                return dossier;
            }
        }

        /// <summary>
        /// Gets the alert information with sources.
        /// </summary>
        /// <value>
        /// The alert information with sources.
        /// </value>
        public static ICollection<string> AlertInfoSources
        {
            get
            {
                var sources = new List<string>
                    {
                        "Accountantspraktijk",
                        "EU Curia",
                        "Eur-Lex",
                        "xJongbloed title give by LI",
                        "Ministerie van Algemene Zaken",
                        "Ministerie van Binnenlandse Zaken en Koninkrijksrelaties",
                        "Ministerie van Justitie",
                        "Ministerraad",
                        "Ned. Jurisprudentie",
                        "Rechtsfilosofie & Rechtstheorie",
                        "Recht.nl",
                        "Rechtspraak.nl",
                        "Statengeneraaldigitaal.nl",
                        "Tijds. v. Veiligheid",
                        "Wetten.nl",
                    };
                return sources;
            }
        }

        /// <summary>
        /// Gets the type of the alert information for search.
        /// </summary>
        /// <value>
        /// The type of the alert information for search.
        /// </value>
        public static ICollection<string> AlertInfoForSearchType
        {
            get
            {
                var alertSearchType = new List<string>
                    {
                        "Uitgebreid"
                    };
                return alertSearchType;
            }
        }

        /// <summary>
        /// Gets the alert information for search for.
        /// </summary>
        /// <value>
        /// The alert information for search for.
        /// </value>
        public static ICollection<string> AlertInfoForSearchFor
        {
            get
            {
                var alertSearchFor = new List<string>
                    {
                        "NewsLetter(23-12-2013)"
                    };
                return alertSearchFor;
            }
        }

        /// <summary>
        /// Gets the alert information for filters.
        /// </summary>
        /// <value>
        /// The alert information for filters.
        /// </value>
        public static ICollection<string> AlertInfoForFilters
        {
            get
            {
                var filters = new List<string>
                    {
                        "Alle resultaten > Nederland/Officiële publicaties > 2000-2009 > Eerste Kamer - Stenografische Verslagen > 2005"
                    };
                return filters;
            }
        }

        /// <summary>
        /// Gets the change pinned homepage awareness view model.
        /// </summary>
        /// <value>
        /// The change pinned homepage awareness view model.
        /// </value>
        private static ChangePinnedHomepageAwarenessViewModel ChangePinnedHomepageAwarenessViewModel => new ChangePinnedHomepageAwarenessViewModel
        {
            AwarenessId = 1,
            IsPinned = true,
            HomepageAwarenessId = 2
        };

        /// <summary>
        /// Gets the user preference response.
        /// </summary>
        /// <value>
        /// The user preference response.
        /// </value>
        private static UserPreferenceResponse UserPreferenceResponse => new UserPreferenceResponse
        {
            IsShowRssFeedWidgetOnPhp = true,
            IsShowSourceWidgetOnPhp = true,
            IsShowThreeColumnsOnPhp = true,
            IsShowDossierWidgetOnPhp = true,
            IsShowAlertWidgetOnPhp = true,
            IsShowCustomFilterWidgetOnPhp = false,
            IsShowPhpSuggestion = true,
            IsShowResultNumber = false,
            IsShowCustomLinkWidgetOnPhp = true
        };

        /// <summary>
        /// Gets the add RSS feed on personal homepage view model.
        /// </summary>
        /// <value>
        /// The add RSS feed on personal homepage view model.
        /// </value>
        public static AddRssFeedOnPersonalHomepageViewModel AddRssFeedOnPersonalHomepageViewModel
        {
            get
            {
                var viewModel = new AddRssFeedOnPersonalHomepageViewModel
                {
                    FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx",
                    MaxFeed = 10,
                    Id = 289,
                    Name = "Rss Name"
                };
                return viewModel;
            }
        }

        /// <summary>
        /// Gets the add awareness to homepage response.
        /// </summary>
        /// <value>
        /// The add awareness to homepage response.
        /// </value>
        private static AddAwarenessToHomepageResponse AddAwarenessToHomepage
        {
            get
            {
                var response = new AddAwarenessToHomepageResponse
                {
                    AddToHomepageAwarenessListResponse = HomepageAwarenessResponse,
                    Status = ResponseStatus.Success
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage awareness response.
        /// </summary>
        /// <value>
        /// The homepage awareness response.
        /// </value>
        public static ICollection<AddToHomepageAwarenessListResponse> HomepageAwarenessResponse
        {
            get
            {
                var awarenessInfo = new List<AddToHomepageAwarenessListResponse>
                {
                    new AddToHomepageAwarenessListResponse
                    {
                        AwarenessType = AwarenessFixFilterType.Alert,
                        Id = 7935,
                        Name = "Cross ref Search Alert"
                    },
                    new AddToHomepageAwarenessListResponse
                    {
                        AwarenessType = AwarenessFixFilterType.Alert,
                        Id = 2457,
                        Name = "Source Search Alert",
                    },
                    new AddToHomepageAwarenessListResponse
                    {
                        AwarenessType = AwarenessFixFilterType.Alert,
                        Id = 5417,
                        Name = "Dossier Search Alert"
                    }
                };
                awarenessInfo[0].AlertInfo.AddRange(AwarenessInfo);
                awarenessInfo[1].AlertInfo.AddRange(AwarenessInfoForSources);
                awarenessInfo[2].AlertInfo.AddRange(AwarenessInfoForDossier);
                return awarenessInfo;
            }
        }

        /// <summary>
        /// Gets the homepage awareness.
        /// </summary>
        /// <value>
        /// The homepage awareness.
        /// </value>
        private static ICollection<HomepageAwarenessItem> HomepageAwareness
        {
            get
            {
                var awarenessInformation = new List<HomepageAwarenessItem>
                {
                    new HomepageAwarenessItem
                    {
                        HomepageAwarenessId = 1,
                        AwarenessId = 1,
                        Name = "Alert1",
                        IsPinned = true
                    },
                    new HomepageAwarenessItem
                    {
                        HomepageAwarenessId = 2,
                        AwarenessId = 2,
                        Name = "Alert2",
                        IsPinned = false
                    },
                    new HomepageAwarenessItem
                    {
                        HomepageAwarenessId = 3,
                        AwarenessId = 3,
                        Name = "Alert3",
                        IsPinned = true
                    },
                    new HomepageAwarenessItem
                    {
                        HomepageAwarenessId = 4,
                        AwarenessId = 4,
                        Name = "Alert4",
                        IsPinned = false
                    }
                };
                return awarenessInformation;
            }
        }

        /// <summary>
        /// Gets the add custom filter to homepage response.
        /// </summary>
        /// <value>
        /// The add custom filter to homepage response.
        /// </value>
        private static AddCustomFilterToHomepageResponse AddCustomFilterToHomepageResponse
        {
            get
            {
                var response = new AddCustomFilterToHomepageResponse
                {
                    Status = ResponseStatus.Success
                };
                response.AddToHomepageCustomFilters.AddRange(HomepageCustomFilters);
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage custom filters.
        /// </summary>
        /// <value>
        /// The homepage custom filters.
        /// </value>
        private static List<AddToHomepageCustomFilter> HomepageCustomFilters
        {
            get
            {
                var customerFilterInfo = new List<AddToHomepageCustomFilter>();
                var customFilterResponse = new AddToHomepageCustomFilter
                {
                    Id = 372,
                    Name = "Preselection_Profilasede"
                };
                customFilterResponse.MainFilters.AddRange(MainFiltersWithSingleEntry);
                customerFilterInfo.Add(customFilterResponse);
                customFilterResponse = new AddToHomepageCustomFilter
                {
                    Id = 337,
                    Name = "NL/Rechtspraak(3)"
                };
                customFilterResponse.AdvancePreSelectionFilters.AddRange(AdvancePreSelectionFilterWithShowFilterWithOptionText);
                customerFilterInfo.Add(customFilterResponse);
                customFilterResponse = new AddToHomepageCustomFilter
                {
                    Id = 337,
                    Name = "NL/Rechtspraak(4)"
                };
                customFilterResponse.AdvancePreSelectionFilters.AddRange(AdvancePreSelectionFilter);
                customerFilterInfo.Add(customFilterResponse);

                return customerFilterInfo;
            }
        }

        /// <summary>
        /// Gets the add custom filter to homepage response with no record.
        /// </summary>
        /// <value>
        /// The add custom filter to homepage response with no record.
        /// </value>
        private static AddCustomFilterToHomepageResponse AddCustomFilterToHomepageResponseWithNoRecord
        {
            get
            {
                var response = new AddCustomFilterToHomepageResponse
                {
                    Status = ResponseStatus.Success
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the add custom filter to homepage response with maximum limit reach message.
        /// </summary>
        /// <value>
        /// The add custom filter to homepage response with maximum limit reach message.
        /// </value>
        private static AddCustomFilterToHomepageResponse AddCustomFilterToHomepageResponseWithMaxLimitReachMessage
        {
            get
            {
                var response = new AddCustomFilterToHomepageResponse
                {
                    Status = ResponseStatus.MaxLimitReached
                };
                return response;
            }
        }

        #endregion

        #region Method

        /// <summary>
        /// Scenario: Test Index action when personal home page feature feature on for php
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockUserPreferencesServiceProxy.Expect(x => x.GetWidgetsOnPhpList(1)).Return(UserPreferenceResponse);
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.GetHomepageWidgetsPositionByUserId(1)).Return(GetWidgetsPosition()).IgnoreArguments();
            _mockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.MainPage)).Return(true).IgnoreArguments();
            SessionManager.UserId = 1;
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = (PersonalHomeViewModel)actual.Model;
            Assert.AreEqual(true, model.AutoLaunchMainPageTour);
        }


        /// <summary>
        /// Scenario: Test Index action when new user not allow to auto launch search tour
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexAllowSearchTourAutoLaunchTest()
        {
            //Arrange
            MockUserPreferencesServiceProxy.Expect(x => x.GetWidgetsOnPhpList(1)).Return(UserPreferenceResponse);
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.GetHomepageWidgetsPositionByUserId(1)).Return(GetWidgetsPosition()).IgnoreArguments();
            _mockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.Search)).Return(true);
            SessionManager.UserId = 1;
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = (PersonalHomeViewModel)actual.Model;
            Assert.AreEqual(false, model.AutoLaunchMainPageTour);
            Assert.AreEqual(true, model.AutoLaunchSearchTour);
        }

        /// <summary>
        /// Scenario: Test Index action for AutoTriggerTour of PersonalHomepage on php
        /// Expectation: Result should return true.
        /// </summary>
        [TestMethod]
        public void IndexWithPersonalHomepageTest()
        {
            //Arrange
            MockUserPreferencesServiceProxy.Expect(x => x.GetWidgetsOnPhpList(1)).Return(UserPreferenceResponse);
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.GetHomepageWidgetsPositionByUserId(1)).Return(GetWidgetsPosition()).IgnoreArguments();
            _mockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.PersonalHomepage)).Return(true);
            SessionManager.UserId = 1;

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = (PersonalHomeViewModel)actual.Model;
            Assert.AreEqual(false, model.AutoLaunchMainPageTour);
            Assert.AreEqual(false, model.AutoLaunchSearchTour);
            Assert.AreEqual(true, model.AutoLaunchPersonalHomepageTour);
        }

        /// <summary>
        /// Scenario: Test get rss list action 
        /// Expectation: Rss feed list should not be null.
        /// </summary>
        [TestMethod]
        public void GetRssListTest()
        {
            // Arrange
            var response = TestData.RssFeedResponseData;
            SessionManager.UserId = TestUserData.UserId;
            MockRssServiceProxy.Expect(x => x.GetRssFeed(0)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetRssFeedList();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var rss = jsonToken.GetObject<List<RssFeedResponse>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.IsNotNull(rss, "Rss List should not be null");
            Assert.AreEqual(response.Count, rss.Count, "Invalid count");
            Assert.AreEqual(response[0].Id, rss[0].Id, "Invalid Id");
            Assert.AreEqual(response[0].Title, rss[0].Title, "Invalid Title");
            Assert.AreEqual(response[0].Description, rss[0].Description, "Invalid Description");
            Assert.IsNotNull(rss[0].Documents, "Documents not be null");
            Assert.AreEqual(response[0].Documents.Count, rss[0].Documents.Count, "Invalid Documents Count");
            Assert.AreEqual(response[0].NewResultCount, rss[0].NewResultCount, "Invalid NewResultCount");
            Assert.AreEqual(response[0].Status, rss[0].Status, "Invalid Status");
        }

        /// <summary>
        /// Scenario: Test get rss list action for null response
        /// Expectation: Method should return false in success
        /// </summary>
        [TestMethod]
        public void GetRssListForNullResponseTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockRssServiceProxy.Expect(x => x.GetRssFeed(0)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetRssFeedList();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test get home page dossier list action 
        /// Expectation:  dossiers list should not be null
        /// </summary>
        [TestMethod]
        public void GetHomepageDossiersTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockDossierServiceProxy.Expect(x => x.GetHomepageDossiers(0)).Return(HomepageDossierResponse).IgnoreArguments();

            // Act
            var actual = _target.GetHomepageDossiers();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var dossiers = jsonToken.GetObject<HomepageDossierResponse>("response");
            Assert.IsNotNull(dossiers.PinnedDossiers, "dossier pinned List should not be null");
            Assert.IsNotNull(dossiers.UnpinnedDossiers, "dossier unpinned List should not be null");
            Assert.AreEqual(HomepageDossierResponse.PinnedDossiers.Count, dossiers.PinnedDossiers.Count, "Invalid count");
            Assert.AreEqual(HomepageDossierResponse.UnpinnedDossiers.Count, dossiers.UnpinnedDossiers.Count, "Invalid count");
            Assert.AreEqual(HomepageDossierResponse.UnpinnedDossiers.ElementAt(0).DossierId, dossiers.UnpinnedDossiers.ElementAt(0).DossierId, "Invalid Id");
            Assert.AreEqual(HomepageDossierResponse.UnpinnedDossiers.ElementAt(0).SubDossierId, dossiers.UnpinnedDossiers.ElementAt(0).SubDossierId, "Invalid SubDossierId");
            Assert.AreEqual(HomepageDossierResponse.UnpinnedDossiers.ElementAt(0).Name, dossiers.UnpinnedDossiers.ElementAt(0).Name, "Invalid Name");
            Assert.AreEqual(HomepageDossierResponse.UnpinnedDossiers.ElementAt(0).LastModifiedDate, dossiers.UnpinnedDossiers.ElementAt(0).LastModifiedDate, "Invalid LastModifiedDate");
            Assert.AreEqual(HomepageDossierResponse.UnpinnedDossiers.ElementAt(0).DossierNote, dossiers.UnpinnedDossiers.ElementAt(0).DossierNote, "Invalid DossierNote");
            Assert.AreEqual(TextResources.SharingTypePrivateText, dossiers.UnpinnedDossiers.ElementAt(0).DossierType, "Invalid DossierType");
            Assert.AreEqual(HomepageDossierResponse.PinnedDossiers.ElementAt(0).DossierId, dossiers.PinnedDossiers.ElementAt(0).DossierId, "Invalid Id");
            Assert.AreEqual(HomepageDossierResponse.PinnedDossiers.ElementAt(0).SubDossierId, dossiers.PinnedDossiers.ElementAt(0).SubDossierId, "Invalid SubDossierId");
            Assert.AreEqual(HomepageDossierResponse.PinnedDossiers.ElementAt(0).Name, dossiers.PinnedDossiers.ElementAt(0).Name, "Invalid Name");
            Assert.AreEqual(HomepageDossierResponse.PinnedDossiers.ElementAt(0).LastModifiedDate, dossiers.PinnedDossiers.ElementAt(0).LastModifiedDate, "Invalid LastModifiedDate");
            Assert.AreEqual(HomepageDossierResponse.PinnedDossiers.ElementAt(0).DossierNote, dossiers.PinnedDossiers.ElementAt(0).DossierNote, "Invalid DossierNote");
            Assert.AreEqual(TextResources.Group, dossiers.PinnedDossiers.ElementAt(0).DossierType, "Invalid DossierType");
            Assert.AreEqual(TextResources.Company, dossiers.PinnedDossiers.ElementAt(1).DossierType, "Invalid DossierType");
        }

        /// <summary>
        /// Scenario: Test get home page pinned dossier list  
        /// Expectation: Method should return pinned dossiers
        /// </summary>
        [TestMethod]
        public void GetHomepageDossiersPinnedTest()
        {
            // Arrange
            MockDossierServiceProxy.Expect(x => x.GetHomepageDossiers(0)).Return(HomepageDossierPinnedData).IgnoreArguments();

            // Act
            var actual = _target.GetHomepageDossiers();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var dossiers = jsonToken.GetObject<HomepageDossierResponse>("response");
            Assert.IsNotNull(dossiers.PinnedDossiers, "dossier pinned List should not be null");
            Assert.AreEqual(0, dossiers.UnpinnedDossiers.Count, "dossier unpinned List should be null");
        }

        /// <summary>
        /// Scenario: Test get home page unpinned dossier list 
        /// Expectation: Method should return unpinned dossiers
        /// </summary>
        [TestMethod]
        public void GetHomepageDossiersUnpinnedTest()
        {
            // Arrange
            MockDossierServiceProxy.Expect(x => x.GetHomepageDossiers(0)).Return(HomepageDossierUnpinnedData).IgnoreArguments();

            // Act
            var actual = _target.GetHomepageDossiers();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var dossiers = jsonToken.GetObject<HomepageDossierResponse>("response");
            Assert.AreEqual(0, dossiers.PinnedDossiers.Count, "dossier pinned List should be null");
            Assert.IsNotNull(dossiers.UnpinnedDossiers, "dossier unpinned List should not be null");
        }

        /// <summary>
        /// Scenario: Test get home page dossier list action for null response.
        /// Expectation: Method should return false in success
        /// </summary>
        [TestMethod]
        public void GetHomepageDossiersNullResponseTest()
        {
            // Arrange
            MockDossierServiceProxy.Expect(x => x.GetHomepageDossiers(0)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetHomepageDossiers();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test get news list  action 
        /// Expectation: News list should not be null.
        /// </summary>
        [TestMethod]
        public void GetNewsListTest()
        {
            // Arrange
            var response = TestData.HomepageNewsData.ToList();
            SessionManager.UserId = TestUserData.UserId;
            MockHomepageNewsServiceProxy.Expect(x => x.GetHomepageNews(0)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetNewsList();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var news = jsonToken.GetObject<List<HomepageNews>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.IsNotNull(news, "News List should not be null");
            Assert.AreEqual(response.Count, news.Count, "Invalid count");
            Assert.AreEqual(response[0].NewsId, news[0].NewsId, "Invalid NewsId");
            Assert.AreEqual(response[0].NewsDescription, news[0].NewsDescription, "Invalid NewsDescription");
            Assert.AreEqual(response[0].NewsTitle, news[0].NewsTitle, "Invalid NewsTitle");
            Assert.AreEqual(response[0].Category, news[0].Category);
        }

        /// <summary>
        /// Scenario: Test get news list action for null response
        /// Expectation: Method should return false in success
        /// </summary>
        [TestMethod]
        public void GetNewsListForNullResponseTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockHomepageNewsServiceProxy.Expect(x => x.GetHomepageNews(0)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetNewsList();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test get company news list action 
        /// Expectation: Company News list should not be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyNewsListTest()
        {
            // Arrange
            var response = TestData.HomepageCompanyNewsData.ToList();
            SessionManager.UserId = TestUserData.UserId;
            MockHomepageNewsServiceProxy.Expect(x => x.GetHomepageCompanyNews(0)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetCompanyNewsList();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var news = jsonToken.GetObject<List<HomepageNews>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.IsNotNull(news, "News List should not be null");
            Assert.AreEqual(response.Count, news.Count, "Invalid count");
            Assert.AreEqual(response[0].NewsId, news[0].NewsId, "Invalid NewsId");
            Assert.AreEqual(response[0].NewsDescription, news[0].NewsDescription, "Invalid NewsDescription");
            Assert.AreEqual(response[0].NewsTitle, news[0].NewsTitle, "Invalid NewsTitle");
            Assert.AreEqual(response[0].Category, news[0].Category);
        }

        /// <summary>
        /// Scenario: Test get company news list action for null response
        /// Expectation: Method should return false in success
        /// </summary>
        [TestMethod]
        public void GetCompanyNewsListForNullResponseTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockHomepageNewsServiceProxy.Expect(x => x.GetHomepageCompanyNews(0)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetCompanyNewsList();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User selects sub dossier value from lightbox to add this value on personal home page.
        /// Expectation: Actual values should return success, pageRefresh as true and selfRedirect value as false.
        /// </summary>
        [TestMethod]
        public void AddDossierOnHomepageWithSuccessStatusTest()
        {
            // Arrange
            MockDossierServiceProxy.Expect(x => x.AddDossierOnHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int dossierId = 1576;
            const int subDossierId = 45479;

            // Act
            var actual = _target.AddDossierOnHomepage(dossierId, subDossierId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
            var viewModel = actual.GetObject<AddDossierOnPersonalHomepageViewModel>("response");
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Success, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.HomepageDossierSuccessMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User tries to add dossier value on personal home page which does not have access to him .
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void AddDossierOnHomepageWithNoAccessStatusTest()
        {
            // Arrange
            MockDossierServiceProxy.Expect(x => x.AddDossierOnHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int dossierId = 91;

            // Act
            var actual = _target.AddDossierOnHomepage(dossierId, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User already added maximum allowed items for dossier on homepage but User tries to add dossier value forcefully on personal home page.
        /// Expectation: Partial view should display maximum limit to add dossier on homepage reached.
        /// </summary>
        [TestMethod]
        public void AddDossierOnHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            MockDossierServiceProxy.Expect(x => x.AddDossierOnHomepage(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int dossierId = 91;

            // Act
            var actual = _target.AddDossierOnHomepage(dossierId, null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            var viewModel = actual.GetObject<AddDossierOnPersonalHomepageViewModel>("response");
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.HomepageMaximumLimitForDossierReachedMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User selects source value from lightbox to add this value on personal home page.
        /// Expectation: Actual values should return success, selfRedirect as true and pageRefresh value as false.
        /// </summary>
        [TestMethod]
        public void AddSourceOnHomepageWithSuccessStatusTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.SaveSourceOnHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int titleId = 1404;

            // Act
            var actual = _target.AddSourceOnHomepage(titleId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User selects source value from lightbox to add this value on personal home page.
        /// Expectation: Actual values should return success, pageRefresh and selfRedirect value as false. And view model should return max limit reached to add source on home page message.
        /// </summary>
        [TestMethod]
        public void AddSourceOnHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.SaveSourceOnHomepage(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int titleId = 1222;

            // Act
            var actual = _target.AddSourceOnHomepage(titleId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AddSourceOnPersonalHomepageViewModel>("response");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(TextResources.HomepageMaximumLimitForSourceReachedMessage, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User selects source value from lightbox to add this value on personal home page.
        /// Expectation: Actual values should return success, pageRefresh and selfRedirect value as false. And view model should return source already exist on home page message.
        /// </summary>
        [TestMethod]
        public void AddSourceOnHomepageWithSourceAlreadyExistStatusTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.SaveSourceOnHomepage(null)).Return(ResponseStatus.SourceAlreadyExist).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int titleId = 1234;

            // Act
            var actual = _target.AddSourceOnHomepage(titleId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AddSourceOnPersonalHomepageViewModel>("response");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(TextResources.HomepageSourceAlreadyAddedMessage, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User selects source value from lightbox to add this value on personal home page.
        /// Expectation: Actual values should return success, pageRefresh and selfRedirect value as false. And view model should return invalid data on home page message.
        /// </summary>
        [TestMethod]
        public void AddSourceOnHomepageWithInvalidStatusTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.SaveSourceOnHomepage(null)).Return(ResponseStatus.Invalid).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int titleId = 1222;

            // Act
            var actual = _target.AddSourceOnHomepage(titleId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AddSourceOnPersonalHomepageViewModel>("response");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(TextResources.InvalidData, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test log php click usage event action
        /// Expectation: Result should be empty as it is async call and does not return anything
        /// </summary>
        [TestMethod]
        public void LogPhpClickUsageEventTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            // Act
            var actual = _target.LogPhpClickUsageEvent(string.Empty, string.Empty);

            // Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: When user enter search text for sources and sources available
        /// Expectation: Source light box will display with entered search text related source
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenDataBySearchTextTest()
        {
            // Arrange
            var response = TestData.SourceResponseModel;
            MockSearchSourceServiceProxy.Expect(x => x.GetSources(null)).Return(response).IgnoreArguments();
            ArrangeSourceSessionData();
            const string searchText = "recht";

            //Act
            var actual = _target.GetSelectedBronnenDataBySearchText(searchText) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(searchText, viewModel.SearchText);
            Assert.AreEqual(response.Sources.Count, viewModel.Sources.Count);
        }

        /// <summary>
        /// Scenario: When user enter search text for sources and sources not available
        /// Expectation: Source lightbox will display with error message that No source found
        /// </summary>
        [TestMethod]
        public void GetEmptyBronnenDataBySearchTextTest()
        {
            //Arrange
            MockSearchSourceServiceProxy.Expect(x => x.GetSources(null)).Return(null).IgnoreArguments();
            ArrangeSourceSessionData();
            const string searchText = "rechtlegal";

            //Act
            var actual = _target.GetSelectedBronnenDataBySearchText(searchText) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(searchText, viewModel.SearchText);
            Assert.AreEqual(0, viewModel.Sources.Count);
            Assert.AreEqual(TextResources.HomepageNoSourceFoundMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: When user selects law area option and group from lightbox
        /// Expectation: Source lightbox will display with selected source records with group
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenDataByGroupIdAndDisplayModeTest()
        {
            // Arrange
            var response = TestData.SourceSelectionResponseModelForLawArea;
            MockSearchSourceServiceProxy.Expect(x => x.GetSources(null)).Return(response).IgnoreArguments();
            ArrangeSourceSessionData();
            const string groupNavigation = "Algemeen";
            var displayMode = SourceSelectionDisplayMode.LawArea;

            //Act
            var actual = _target.GetSelectedBronnenDataByGroupIdAndDisplayMode(displayMode, groupNavigation);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.GetObject<AddSourceOnPersonalHomepageViewModel>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(response.Sources.Count, viewModel.Sources.Count);
        }

        /// <summary>
        /// Scenario: get navigations with publisher navigation group item selected
        /// Expectation: result should match with expected result
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenDataByGroupIdAndDisplayModePublisherTest()
        {
            // Arrange
            var response = TestData.SourceSelectionResponseModelForPublisher;
            MockSearchSourceServiceProxy.Expect(x => x.GetSources(null)).Return(response).IgnoreArguments();
            ArrangeSourceSessionData();
            const string groupNavigation = "BJu";
            var displayMode = SourceSelectionDisplayMode.Publisher;

            //Act
            var actual = _target.GetSelectedBronnenDataByGroupIdAndDisplayMode(displayMode, groupNavigation);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.GetObject<AddSourceOnPersonalHomepageViewModel>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(response.Sources.Count, viewModel.Sources.Count);
        }

        /// <summary>
        /// Scenario: get navigations with source type navigation group item selected
        /// Expectation: result should match with expected result
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenDataByGroupIdAndDisplayModeSourceTypeTest()
        {
            // Arrange
            var response = TestData.SourceSelectionResponseModelForSourceType;
            MockSearchSourceServiceProxy.Expect(x => x.GetSources(null)).Return(response).IgnoreArguments();
            ArrangeSourceSessionData();
            const string groupNavigation = "Tijdschriften";
            var displayMode = SourceSelectionDisplayMode.PubType;

            //Act
            var actual = _target.GetSelectedBronnenDataByGroupIdAndDisplayMode(displayMode, groupNavigation);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.GetObject<AddSourceOnPersonalHomepageViewModel>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(response.Sources.Count, viewModel.Sources.Count);
        }

        /// <summary>
        /// Scenario: user clicks on rechtsgebied option from source lightbox
        /// Expectation: Source lightbox will display group values 
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenTypeDataForOnlyLawAreaModeTest()
        {
            // Arrange
            var response = TestData.SourceCategoryResponseForLawArea;
            MockLawAreaServiceProxy.Expect(x => x.GetLawAreas(null)).Return(response).IgnoreArguments();
            ArrangeSourceSessionData();
            var displayMode = SourceSelectionDisplayMode.OnlyLawArea;

            //Act
            var actual = _target.GetSelectedBronnenTypeData(displayMode) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(response.Navigation.Count, viewModel.Navigation.Count);
        }

        /// <summary>
        /// Scenario: user clicks on rechtsgebied option from source lightbox
        /// Expectation: Source lightbox will display no source found error message
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenTypeDataMethodWithNullValuesTest()
        {
            // Arrange
            MockLawAreaServiceProxy.Expect(x => x.GetLawAreas(null)).Return(null).IgnoreArguments();
            ArrangeSourceSessionData();
            var displayMode = SourceSelectionDisplayMode.OnlyLawArea;

            //Act
            var actual = _target.GetSelectedBronnenTypeData(displayMode) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(0, viewModel.Navigation.Count);
            Assert.AreEqual(TextResources.HomepageNoSourceFoundMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: user clicks on uitgever option from source lightbox
        /// Expectation: Source lightbox will display group data for selected mode
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenTypeDataWithPublisherModeTest()
        {
            // Arrange
            var response = TestData.SourceModelForPublisher;
            MockPublisherServiceProxy.Expect(x => x.GetPublishers(null)).Return(response).IgnoreArguments();
            ArrangeSourceSessionData();
            var displayMode = SourceSelectionDisplayMode.OnlyPublisher;

            //Act
            var actual = _target.GetSelectedBronnenTypeData(displayMode) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(false, viewModel.IsAllowSearchText);
            Assert.AreEqual(response.Navigation.Count, viewModel.Navigation.Count);
        }

        /// <summary>
        /// Scenario: user clicks on Naslagwerken option from source lightbox
        /// Expectation: Source lightbox will display source data for selected mode
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenTypeDataWithNaslagwerkenModeTest()
        {
            //Arrange
            MockSearchSourceServiceProxy.Expect(x => x.GetReferenceBooks(null)).Return(TestData.SourceSelectionModelWithDisplayModeNaslagwerken).IgnoreArguments();
            ArrangeSourceSessionData();
            var displayMode = SourceSelectionDisplayMode.Naslagwerken;

            //Act
            var actual = _target.GetSelectedBronnenTypeData(displayMode) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(false, viewModel.IsAllowSearchText);
            Assert.AreEqual(TestData.AddBronnenViewModelForNaslagwerkenDisplayMode.Sources.Count, viewModel.Sources.Count);
            Assert.AreEqual(TestData.AddBronnenViewModelForNaslagwerkenDisplayMode.DisplayMode, viewModel.DisplayMode);
        }

        /// <summary>
        /// Scenario: user clicks on brontype  option from source lightbox
        /// Expectation: Source lightbox will display group data for selected mode
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenTypeDataWithOnlyPubTypeModeTest()
        {
            // Arrange
            var response = TestData.SourceCategoryResponseForSourceTypes;
            MockSourceTypeServiceProxy.Expect(x => x.GetSourceTypes(null)).Return(response).IgnoreArguments();
            ArrangeSourceSessionData();
            var displayMode = SourceSelectionDisplayMode.OnlyPubType;

            //Act
            var actual = _target.GetSelectedBronnenTypeData(displayMode) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(response.Navigation.Count, viewModel.Navigation.Count);
        }

        /// <summary>
        /// Scenario: user directly calls GetSelectedBronnenTypeData methods without having display mode parameter
        /// Expectation: Source lightbox will display all 4 display mode but it will not display search text option 
        /// </summary>
        [TestMethod]
        public void GetSelectedBronnenTypeDataMethodWithBlankDisplayModeTest()
        {
            //Act
            var actual = _target.GetSelectedBronnenTypeData(null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(0, viewModel.Sources.Count);
        }

        /// <summary>
        /// Scenario: When user clicks on home page or just logged in to li application and he/she already added some source to home page.
        /// Expectation: New homepage view displays added sources
        /// </summary>
        [TestMethod]
        public void GetSourceListForHomepageTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.GetSourcesForHomepage(null)).Return(TestData.HomepageSourceResponsesItems).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            // Act
            var actual = _target.GetSourceListForHomepage();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var responseModel = actual.GetObject<HomepageSourceListResponse>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(1, responseModel.PinnedSources.Count);
            Assert.AreEqual(1, responseModel.UnpinnedSources.Count);
        }

        /// <summary>
        /// Scenario: When user clicks on new home page or just logged in to li application.
        /// Expectation: No source displays on homepage view
        /// </summary>
        [TestMethod]
        public void GetSourceListForHomepageMethodWithNotAddedAnySourceTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.GetSourcesForHomepage(null)).Return(null).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            // Act
            var actual = _target.GetSourceListForHomepage();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user clicks on add button in source block.
        /// Expectation: Add source to homepage light box display with textbox placeholder and 4 different display mode
        /// </summary>
        [TestMethod]
        public void LoadBronnenOnPersonalHomepageTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadBronnenOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(true, viewModel.IsAllowSearchText);
            Assert.AreEqual(TextResources.Search, viewModel.SearchText);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in source block.
        /// Expectation: Add source to homepage light box does not display
        /// </summary>
        [TestMethod]
        public void LoadBronnenOnPersonalHomepageWithNullSessionUserIdValueTest()
        {
            //Act
            var actual = _target.LoadBronnenOnPersonalHomepage() as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user clicks on add button in dossier block.
        /// Expectation: Add dossier to homepage light box display with dossier records
        /// </summary>
        [TestMethod]
        public void LoadAddDossierOnPersonalHomepageTest()
        {
            // Arrange
            const int companyId = 711;
            MockDossierServiceProxy.Expect(x => x.GetAddToHomepageDossiers(0, companyId)).Return(AddDossierToHomepageResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadAddDossierOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddDossierOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(DossierInfo.Count, viewModel.DossierInfo.Count);
            Assert.AreEqual(DossierInfo.ElementAt(0).Name, viewModel.DossierInfo.ElementAt(0).Name);
            Assert.AreEqual(DossierInfo.ElementAt(0).HomepageDossierList.Count, viewModel.DossierInfo.ElementAt(0).HomepageDossierList.Count);
            Assert.AreEqual(DossierInfo.ElementAt(0).HomepageDossierList.ElementAt(0).Name, viewModel.DossierInfo.ElementAt(0).HomepageDossierList.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in dossier block.
        /// Expectation: Add dossier to homepage light box display with no dossier found message
        /// </summary>
        [TestMethod]
        public void LoadAddDossierOnPersonalHomepageMethodWithNoRecordsTest()
        {
            // Arrange
            const int companyId = 711;
            MockDossierServiceProxy.Expect(x => x.GetAddToHomepageDossiers(0, companyId)).Return(TestData.AddDossierToHomepageResponseWithNoRecord).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadAddDossierOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddDossierOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.HomepageNoDossierFoundMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in rss block.
        /// Expectation: Add rss to homepage light box display
        /// </summary>
        [TestMethod]
        public void LoadAddRssFeedOnPersonalHomepageTest()
        {
            //Act
            var actual = _target.LoadAddRssFeedOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddRssFeedOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(5, viewModel.RssFeedCount.Count);
        }

        /// <summary>
        /// Scenario: User change pinned dossier on personal home page.
        /// Expectation: Selected value should be modify on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedDossierOnPersonalHomepageWithSuccessStatusTest()
        {
            // Arrange
            MockDossierServiceProxy.Expect(x => x.ChangePinnedDossierStatusOfPersonalHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedDossierStatusOfPersonalHomepage(1, 2, true) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User change pinned dossier on personal home page with max limit reach.
        /// Expectation: Selected value should not be changed on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedDossierOnPersonalHomepageWithMaxLimitReachStatusTest()
        {
            // Arrange
            MockDossierServiceProxy.Expect(x => x.ChangePinnedDossierStatusOfPersonalHomepage(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedDossierStatusOfPersonalHomepage(1, 2, true) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User change pinned dossier on personal home page without access.
        /// Expectation: Selected value should not be changed on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedDossierOnPersonalHomepageWithNoAccessStatusTest()
        {
            // Arrange
            MockDossierServiceProxy.Expect(x => x.ChangePinnedDossierStatusOfPersonalHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedDossierStatusOfPersonalHomepage(1, 2, true) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User change pinned source on personal home page.
        /// Expectation: Selected value should be modify on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedSourceOnPersonalHomepageWithSuccessStatusTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.ChangePinnedSourceStatusOfPersonalHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedSourceStatusOfPersonalHomepage(1, true) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User change pinned source on personal home page with max limit reach.
        /// Expectation: Selected value should not be changed on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedSourceOnPersonalHomepageWithMaxLimitReachStatusTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.ChangePinnedSourceStatusOfPersonalHomepage(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedSourceStatusOfPersonalHomepage(1, true) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User enter rss values from lightbox to add this value on personal home page.
        /// Expectation: Selected value should be added on personal home page.
        /// </summary>
        [TestMethod]
        public void SaveAddRssFeedOnPersonalHomepageWithSuccessStatusTest()
        {
            // Arrange
            MockRssServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(TestData.AddRssFeedOnPersonalHomepageViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User enter rss values from lightbox to add this value on personal home page.
        /// Expectation: Returns a message, if rss is not valid.
        /// </summary>
        [TestMethod]
        public void SaveAddRssFeedOnPersonalHomepageWithInvalidRssTest()
        {
            // Arrange
            MockRssServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(RssFeedWithInvalidUrl) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddRssFeedOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.AddRssFeedInvalidUrlMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User enter rss values from lightbox to add this value on personal home page.
        /// Expectation: Replaces space, if rss url contains it.
        /// </summary>
        [TestMethod]
        public void SaveAddRssFeedOnPersonalHomepageWithSpaceInRssTest()
        {
            // Arrange
            MockRssServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(RssFeedWithSpaceInUrl) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User enter rss values from lightbox to add this value on personal home page and this value already saved in db table
        /// Expectation: Add rss lightbox will display with message that url already exist
        /// </summary>
        [TestMethod]
        public void SaveAddRssFeedOnPersonalHomepageWithRecordAlreadyExistStatusTest()
        {
            // Arrange
            MockRssServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.RssFeedUrlAlreadyExist).IgnoreArguments();
            ArrangeSessionData();
            const int rssFeedCount = 5;

            // Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(TestData.AddRssFeedOnPersonalHomepageViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddRssFeedOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(rssFeedCount, viewModel.RssFeedCount.Count);
            Assert.AreEqual(TextResources.AddRssFeedUrlAlreadyExistMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User enter rss values from lightbox to add this value on personal home page.
        /// Expectation: Add rss lightbox will display message that Maximum limit of RSS-feed element reached
        /// </summary>
        [TestMethod]
        public void SaveAddRssFeedOnPersonalHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            MockRssServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.RssMaximumLimitReached).IgnoreArguments();
            ArrangeSessionData();
            const int rssFeedCount = 5;

            // Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(TestData.AddRssFeedOnPersonalHomepageViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddRssFeedOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(rssFeedCount, viewModel.RssFeedCount.Count);
            Assert.AreEqual(TextResources.AddRssFeedMaximumLimitReachedMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User tries to add rss value from lightbox and session time out.
        /// Expectation: save rss lightbox will not be display
        /// </summary>
        [TestMethod]
        public void SaveAddRssFeedOnPersonalHomepageWithNullSessionUserIdValueTest()
        {
            //Act
            var response = TestData.AddRssFeedOnPersonalHomepageViewModel;
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(response) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User enter rss values which are not correct to retrieve data from lightbox to add this value on personal home page
        /// Expectation: Add rss lightbox will display with message that RSS is invalid and can't be added
        /// </summary>
        [TestMethod]
        public void SaveAddRssFeedOnPersonalHomepageWithinErrorStatusTest()
        {
            // Arrange
            MockRssServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.InError).IgnoreArguments();
            ArrangeSessionData();
            const int rssFeedCount = 5;

            // Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(TestData.AddRssFeedOnPersonalHomepageViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddRssFeedOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(rssFeedCount, viewModel.RssFeedCount.Count);
            Assert.AreEqual(TextResources.AddRssFeedInvalidUrl, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User already added maximum allowed dossier items on homepage. User clicks on add button in dossier block.
        /// Expectation: Add dossier to homepage light box display with maximum limit reach to add items on homepage message.
        /// </summary>
        [TestMethod]
        public void LoadAddDossierOnPersonalHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            var response = TestData.AddDossierToHomepageResponseWithMaxLimitReachMessage;
            MockDossierServiceProxy.Expect(x => x.GetAddToHomepageDossiers(0, 0)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadAddDossierOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as MaxLimitReachOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomepageMaximumLimitReachedMessage, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(TextResources.HomepageMaximumPinnedLimitReachedSubMessage, viewModel.SubMessage);
            Assert.AreEqual(WidgetType.Dossier, viewModel.WidgetType);
        }

        /// <summary>
        /// Scenario: User already added maximum allowed source items on homepage. User clicks on add button in source block.
        /// Expectation: Add source to homepage light box display with maximum limit reach to add items on homepage message.
        /// </summary>
        [TestMethod]
        public void LoadBronnenOnPersonalHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.CheckMaxLimitReachToAddSourceOnHomepage(0)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadBronnenOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as MaxLimitReachOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomepageMaximumLimitReachedMessage, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(TextResources.HomepageMaximumPinnedLimitReachedSubMessage, viewModel.SubMessage);
            Assert.AreEqual(WidgetType.Bronnen, viewModel.WidgetType);
        }

        /// <summary>
        /// Scenario: When user want to edit the RSS feed but no data pass for update or any error occur
        /// Expectation: Result should be not be null and return 400 i.e BadRequest as error.
        /// </summary>
        [TestMethod]
        public void LoadEditRssFeedOnPersonalHomepageBadRequestTest()
        {
            // Act
            var actual = _target.LoadEditRssFeedOnPersonalHomepage(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to edit the RSS feed
        /// Expectation: Result should be not be null and returns the partial view with valid data
        /// </summary>
        [TestMethod]
        public void LoadEditRssFeedOnPersonalHomepageTest()
        {
            //Arrange
            const int rssFeedId = 132;
            const int userId = 114754;
            var rssFeedDetail = new RssFeedDetail
            {
                FeedUrl = "http://azure.microsoft.com/blog/2015/03/26/hybrid-cloud-without-the-hassle-simply-connect-to-azure-with-availability-on-demand",
                MaxFeeds = 10
            };
            MockRssServiceProxy.Expect(x => x.GetRssFeedDetail(userId, rssFeedId)).Return(rssFeedDetail).IgnoreArguments();

            // Act
            var actual = _target.LoadEditRssFeedOnPersonalHomepage(rssFeedId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddRssFeedOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(rssFeedDetail.FeedUrl, viewModel.FeedUrl);
            Assert.AreEqual(rssFeedDetail.MaxFeeds, viewModel.FeedCount);
        }

        /// <summary>
        /// Scenario: When user wants to edit already existing rss feed and enters valid data
        /// Expectation: Result should not be null and selected value should be added on personal home page.
        /// </summary>
        [TestMethod]
        public void SaveEditRssFeedOnPersonalHomepageWithSuccessStatusTest()
        {
            // Arrange
            MockRssServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(AddRssFeedOnPersonalHomepageViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user want to edit the rss feed and enter already existing Feed Url in edit mode
        /// Expectation: Result should not be null and lightbox will display with message that Maximum limit
        /// </summary>
        [TestMethod]
        public void SaveEditRssFeedOnPersonalHomepageWithRecordAlreadyExistStatusTest()
        {
            // Arrange
            MockRssServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.RssFeedUrlAlreadyExist).IgnoreArguments();
            ArrangeSessionData();
            const int rssFeedCount = 5;

            // Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(AddRssFeedOnPersonalHomepageViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddRssFeedOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(rssFeedCount, viewModel.RssFeedCount.Count);
            Assert.AreEqual(TextResources.AddRssFeedUrlAlreadyExistMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User tries to edit rss value from lightbox and session time out.
        /// Expectation: Result should not be null and edit rss lightbox will not be display
        /// </summary>
        [TestMethod]
        public void SaveEditRssFeedOnPersonalHomepageWithNullSessionUserIdValueTest()
        {
            //Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(AddRssFeedOnPersonalHomepageViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user want to edit the already existing rss feed and enters URL feed which is not correct to retrieve data
        /// Expectation: Result should not be null and return error on lightbox that RSS is invalid and can't be added
        /// </summary>
        [TestMethod]
        public void SaveEditRssFeedOnPersonalHomepageWithinErrorStatusTest()
        {
            // Arrange
            MockRssServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.InError).IgnoreArguments();
            ArrangeSessionData();
            const int rssFeedCount = 5;

            // Act
            var actual = _target.SaveAddRssFeedOnPersonalHomepage(AddRssFeedOnPersonalHomepageViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddRssFeedOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(rssFeedCount, viewModel.RssFeedCount.Count);
            Assert.AreEqual(TextResources.AddRssFeedInvalidUrl, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: When user clicks on home page or just logged in to li application.
        /// Expectation: personal Homepage view displays suggestion items
        /// </summary>
        [TestMethod]
        public void GetHomepageSuggestionListTest()
        {
            // Arrange
            MockSuggestionServiceProxy.Expect(x => x.GetHomepageSuggestions(1)).Return(HomepageSuggestions).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetHomepageSuggestionList();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            var homepageSuggestion = actual.Data as HomepageSuggestionResult;
            Assert.IsNotNull(homepageSuggestion);
            Assert.AreEqual(true, homepageSuggestion.IsSuccess);
            Assert.AreEqual(HomepageSuggestions.Count, homepageSuggestion.Suggestions.Count);
        }

        /// <summary>
        /// Scenario: User is first time login or user may not search anything.
        /// Expectation: On personal home page suggestion box will not be display
        /// </summary>
        [TestMethod]
        public void GetHomepageSuggestionListWithNullValuesTest()
        {
            // Arrange
            MockSuggestionServiceProxy.Expect(x => x.GetHomepageSuggestions(1)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetHomepageSuggestionList();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var homepageSuggestion = actual.Data as HomepageSuggestionResult;
            Assert.IsNotNull(homepageSuggestion);
            Assert.AreEqual(false, homepageSuggestion.IsSuccess);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in Attenderingen block.
        /// Expectation: Add Attenderingen to homepage light box display with Attenderingen records which are accessible to him
        /// </summary>
        [TestMethod]
        public void LoadAwarenessToAddOnHomepageTest()
        {
            // Arrange
            var expectedResponse = AddAwarenessToHomepage;
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessToAddOnHomepage(0)).Return(expectedResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadAwarenessToAddOnHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as List<AddAwarenessOnPersonalHomepageViewModel>;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(expectedResponse.AddToHomepageAwarenessListResponse.Count, viewModel.Count);
            Assert.AreEqual(expectedResponse.AddToHomepageAwarenessListResponse.ElementAt(0).Name, viewModel[0].Name);
            Assert.AreEqual(expectedResponse.AddToHomepageAwarenessListResponse.ElementAt(0).AlertInfo.Count - 1, viewModel[0].AlertInfo.Count);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in attenderingen block.
        /// Expectation: Add attenderingen to homepage light box display with no alert found message (Logic handle by view itself)
        /// </summary>
        [TestMethod]
        public void LoadAwarenessToAddOnHomepageMethodWithNoRecordsTest()
        {
            // Arrange
            var response = TestData.AddAwarenessToHomepageResponseWithNoRecord;
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessToAddOnHomepage(0)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadAwarenessToAddOnHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddDossierOnPersonalHomepageViewModel;
            Assert.IsNull(viewModel);
        }

        /// <summary>
        /// Scenario: User already added maximum allowed awareness items on homepage. User clicks on add button in attenderingen block.
        /// Expectation: Add attenderingen to homepage light box display with maximum limit reach to add items on homepage message.
        /// </summary>
        [TestMethod]
        public void LoadAwarenessToAddOnHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            var response = TestData.AddAwarenessToHomepageResponseWithMaxLimitReachMessage;
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessToAddOnHomepage(0)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadAwarenessToAddOnHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as MaxLimitReachOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomepageMaximumLimitReachedMessage, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(TextResources.HomepageMaximumPinnedLimitReachedSubMessage, viewModel.SubMessage);
            Assert.AreEqual(WidgetType.Awareness, viewModel.WidgetType);
        }

        /// <summary>
        /// Scenario: User selects awareness value from lightbox to add this value on personal home page.
        /// Expectation: Selected value should be added on personal home page.
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnPersonalHomepageWithSuccessStatusTest()
        {
            // Arrange
            MockAwarenessServiceProxy.Expect(x => x.AddAwarenessOnPersonalHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();
            const int awarenessId = 1;

            // Act
            var actual = _target.AddAwarenessOnPersonalHomepage(awarenessId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(TextResources.HomepageAwarenessSuccessMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User selects awareness value from lightbox to add this value on personal home page.
        /// Expectation: Add awareness lightbox will display with message that Maximum limit to add Attenderingen on homepage reached
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnPersonalHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            MockAwarenessServiceProxy.Expect(x => x.AddAwarenessOnPersonalHomepage(null)).Return(ResponseStatus.MaxAwarenessForHomepageLimitReached).IgnoreArguments();
            ArrangeSessionData();
            const int awarenessId = 1;

            // Act
            var actual = _target.AddAwarenessOnPersonalHomepage(awarenessId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(TextResources.PersonalHomepageMaximumLimitForAwarenessReachedMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User tries to add awareness value on personal home page which does not have access to him.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnPersonalHomepageWithNoAccessStatusTest()
        {
            // Arrange
            MockAwarenessServiceProxy.Expect(x => x.AddAwarenessOnPersonalHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            ArrangeSessionData();
            const int awarenessId = 1;

            // Act
            var actual = _target.AddAwarenessOnPersonalHomepage(awarenessId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User tries to get awareness list on personal home page.
        /// Expectation: Test method should return awareness list.
        /// </summary>
        [TestMethod]
        public void GetHomepageAwarenessTest()
        {
            // Arrange
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessForHomepage(1, 1)).Return(HomepageAwareness).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetHomepageAwareness();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var alerts = jsonToken.GetObject<AwarenessHomepageViewModel>("response");
            Assert.IsNotNull(alerts.PinnedAwareness);
            Assert.IsNotNull(alerts.UnpinnedAwareness);
            Assert.AreEqual(2, alerts.PinnedAwareness.Count);
            Assert.AreEqual(2, alerts.UnpinnedAwareness.Count);
            Assert.AreEqual(1, alerts.PinnedAwareness.ElementAt(0).AwarenessId);
            Assert.AreEqual(1, alerts.PinnedAwareness.ElementAt(0).HomepageAwarenessId);
            Assert.AreEqual("Alert1", alerts.PinnedAwareness.ElementAt(0).Name);
            Assert.AreEqual(2, alerts.UnpinnedAwareness.ElementAt(0).AwarenessId);
            Assert.AreEqual(2, alerts.UnpinnedAwareness.ElementAt(0).HomepageAwarenessId);
            Assert.AreEqual("Alert2", alerts.UnpinnedAwareness.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: User tries to get awareness list on personal home page for no alerts.
        /// Expectation: Test method should return success false.
        /// </summary>
        [TestMethod]
        public void GetHomepageAwarenessNullTest()
        {
            // Arrange
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessForHomepage(1, 1)).Return(null).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetHomepageAwareness();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user clicks on add custom filter button of personal homepage.
        /// Expectation: Add custom filter to homepage light box display with custom filter records which are accessible to him
        /// </summary>
        [TestMethod]
        public void LoadAddCustomFilterOnPersonalHomepageTest()
        {
            // Arrange
            var expectedResponse = AddCustomFilterToHomepageResponse;
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.GetAddToHomepageCustomFilters(0, 0)).Return(expectedResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadAddCustomFilterOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as List<AddCustomFilterOnPersonalHomepageViewModel>;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.Count, viewModel.Count);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(0).Name, viewModel[0].Name);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(1).Name, viewModel[1].Name);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(0).MainFilters.Count, viewModel[0].CustomFilterInfo.Count);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(2).Name, viewModel[2].Name);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(1).AdvancePreSelectionFilters.Count, viewModel[1].CustomFilterInfo.Count);
        }

        /// <summary>
        /// Scenario: When user clicks on add custom filter button of personal homepage.
        /// Expectation: Add custom filter to homepage light box display with no alert found message.
        /// </summary>
        [TestMethod]
        public void LoadAddCustomFilterOnPersonalHomepageWithNoRecordsTest()
        {
            // Arrange
            var response = AddCustomFilterToHomepageResponseWithNoRecord;
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.GetAddToHomepageCustomFilters(0, 0)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadAddCustomFilterOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddCustomFilterOnPersonalHomepageViewModel;
            Assert.IsNull(viewModel);
        }

        /// <summary>
        /// Scenario: User already added maximum allowed custom filter items on homepage. User clicks on add custom filter button of personal homepage.
        /// Expectation: Add custom filter to homepage light box display with maximum limit reach to add items on homepage message.
        /// </summary>
        [TestMethod]
        public void LoadAddCustomFilterOnPersonalHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            var response = AddCustomFilterToHomepageResponseWithMaxLimitReachMessage;
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.GetAddToHomepageCustomFilters(0, 0)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadAddCustomFilterOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as MaxLimitReachOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomepageMaximumLimitReachedMessage, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(TextResources.HomepageMaximumPinnedLimitReachedSubMessage, viewModel.SubMessage);
            Assert.AreEqual(WidgetType.CustomFilter, viewModel.WidgetType);
        }

        /// <summary>
        /// Scenario: User selects custom filter value from lightbox to add this value on personal home page.
        /// Expectation: Selected value should be added on personal home page.
        /// </summary>
        [TestMethod]
        public void SaveAddCustomFilterOnPersonalHomepageWithSuccessStatusTest()
        {
            // Arrange
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.AddCustomFilterOnHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.SaveAddCustomFilterOnPersonalHomepage(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(TextResources.HomepageCustomFilterSuccessMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User selects custom filter value from lightbox to add this value on personal home page.
        /// Expectation: Add custom filter lightbox will display with message that Maximum limit to add custom filter on homepage reached
        /// </summary>
        [TestMethod]
        public void SaveAddCustomFilterOnPersonalHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.AddCustomFilterOnHomepage(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.SaveAddCustomFilterOnPersonalHomepage(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(TextResources.PersonalHomepageMaximumLimitForCustomFilterReachedMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User try to add custom filter value on personal home page which does not have access to him.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveAddCustomFilterOnPersonalHomepageWithNoAccessStatusTest()
        {
            // Arrange
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.AddCustomFilterOnHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.SaveAddCustomFilterOnPersonalHomepage(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Change awareness status on personal home page.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void ChangeAwarenessStatusOnPersonalHomepageWithSuccessStatusTest()
        {
            // Arrange
            MockAwarenessServiceProxy.Expect(x => x.ChangeAwarenessStatusOnPersonalHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangeAwarenessStatusOnPersonalHomepage(ChangePinnedHomepageAwarenessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test to get custom filter on homepage
        /// Expectation: Returns custom filter data for homepage.
        /// </summary>
        [TestMethod]
        public void GetHomepageCustomFiltersTest()
        {
            // Arrange
            var response = HomepageCustomFilterResponseData;
            SessionManager.UserId = TestUserData.UserId;
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.GetCustomFiltersForHomepage(1, 1)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetHomepageCustomFilters();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var customFilter = (HomepageCustomFilterResponse)actual.Data;
            Assert.AreEqual(response.PinnedCustomFilters.Count, customFilter.PinnedCustomFilters.Count);
            Assert.AreEqual(response.PinnedCustomFilters.ElementAt(0).AwarenessId, customFilter.PinnedCustomFilters.ElementAt(0).AwarenessId);
            Assert.AreEqual(response.PinnedCustomFilters.ElementAt(0).SharingType, customFilter.PinnedCustomFilters.ElementAt(0).SharingType);
            Assert.AreEqual(response.PinnedCustomFilters.ElementAt(0).Description, customFilter.PinnedCustomFilters.ElementAt(0).Description);
            Assert.AreEqual(response.PinnedCustomFilters.ElementAt(0).FilterPath, customFilter.PinnedCustomFilters.ElementAt(0).FilterPath);
            Assert.AreEqual(response.PinnedCustomFilters.ElementAt(0).SearchQuery.Count, customFilter.PinnedCustomFilters.ElementAt(0).SearchQuery.Count);
            Assert.AreEqual(response.PinnedCustomFilters.ElementAt(0).SearchQuery[0], customFilter.PinnedCustomFilters.ElementAt(0).SearchQuery[0]);
            Assert.AreEqual(response.PinnedCustomFilters.ElementAt(0).IsPinned, customFilter.PinnedCustomFilters.ElementAt(0).IsPinned);
            Assert.AreEqual(response.UnpinnedCustomFilters.Count, customFilter.UnpinnedCustomFilters.Count);
            Assert.AreEqual(response.UnpinnedCustomFilters.ElementAt(0).AwarenessId, customFilter.UnpinnedCustomFilters.ElementAt(0).AwarenessId);
            Assert.AreEqual(response.UnpinnedCustomFilters.ElementAt(0).SharingType, customFilter.UnpinnedCustomFilters.ElementAt(0).SharingType);
            Assert.AreEqual(response.UnpinnedCustomFilters.ElementAt(0).Description, customFilter.UnpinnedCustomFilters.ElementAt(0).Description);
            Assert.AreEqual(response.UnpinnedCustomFilters.ElementAt(0).FilterPath.Count, customFilter.UnpinnedCustomFilters.ElementAt(0).FilterPath.Count);
            Assert.AreEqual(response.UnpinnedCustomFilters.ElementAt(0).FilterPath[0], customFilter.UnpinnedCustomFilters.ElementAt(0).FilterPath[0]);
            Assert.AreEqual(response.UnpinnedCustomFilters.ElementAt(0).SearchQuery, customFilter.UnpinnedCustomFilters.ElementAt(0).SearchQuery);
            Assert.AreEqual(response.UnpinnedCustomFilters.ElementAt(0).IsPinned, customFilter.UnpinnedCustomFilters.ElementAt(0).IsPinned);
        }

        /// <summary>
        /// Scenario: Test to get custom filter on homepage
        /// Expectation: Returns empty custom filter data.
        /// </summary>
        [TestMethod]
        public void GetHomepageCustomFiltersWithNullResponseTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.GetCustomFiltersForHomepage(1, 1)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetHomepageCustomFilters();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: User change pinned custom filter on personal home page.
        /// Expectation: Selected value should be modify on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCustomFilterOnPersonalHomepageWithSuccessStatusTest()
        {
            // Arrange
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.ChangePinnedCustomFilterStatusOfPersonalHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(ChangePinnedHomepageAwarenessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Change awareness status on personal homepage when max limit reached on personal home page.
        /// Expectation: Result should be maximum limit reached status.
        /// </summary>
        [TestMethod]
        public void ChangeAwarenessStatusOnPersonalHomepageWhenMaxLimitReachedTest()
        {
            // Arrange
            MockAwarenessServiceProxy.Expect(x => x.ChangeAwarenessStatusOnPersonalHomepage(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangeAwarenessStatusOnPersonalHomepage(ChangePinnedHomepageAwarenessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(TextResources.HomepageMaximumLimitForPinnedAwarenessReachedMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Change awareness status on personal homepage with no access.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ChangeAwarenessStatusOnPersonalHomepageWithNoAccessStatusTest()
        {
            // Arrange
            MockAwarenessServiceProxy.Expect(x => x.ChangeAwarenessStatusOnPersonalHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangeAwarenessStatusOnPersonalHomepage(ChangePinnedHomepageAwarenessViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User change pinned awareness on personal home page with null request.
        /// Expectation: Method should return false in success.
        /// </summary>
        [TestMethod]
        public void ChangeAwarenessStatusOnPersonalHomepageWithNullRequestTest()
        {
            // Act
            var actual = _target.ChangeAwarenessStatusOnPersonalHomepage(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User change pinned custom filter on personal home page with max limit reach.
        /// Expectation: Selected value should not be changed on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCustomFilterOnPersonalHomepageWithMaxLimitReachStatusTest()
        {
            // Arrange
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.ChangePinnedCustomFilterStatusOfPersonalHomepage(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(ChangePinnedHomepageAwarenessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User change pinned custom filter on personal home page without access.
        /// Expectation: Selected value should not be changed on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCustomFilterOnPersonalHomepageWithNoAccessStatusTest()
        {
            // Arrange
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.ChangePinnedCustomFilterStatusOfPersonalHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(ChangePinnedHomepageAwarenessViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: User change pinned custom filter on personal home page when pass null request.
        /// Expectation: Method should return false in success.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCustomFilterOnPersonalHomepageWithNullRequestTest()
        {
            // Act
            var actual = _target.ChangePinnedCustomFilterStatusOfPersonalHomepage(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user wants to change the widgets positioning after clicking on the configure button
        /// Expectation: Partial view should display with the column according to layout which user selected
        /// </summary>
        [TestMethod]
        public void LoadConfigWidgetsForPersonalHomepageTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            var userId = SessionManager.UserId ?? 0;
            const int homepageLayout = 3;
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.GetHomepageLayoutByUserId(userId)).Return(homepageLayout).IgnoreArguments();

            // Act
            var actual = _target.LoadConfigWidgetsForPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as WidgetPositionConfigureViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(homepageLayout, viewModel.HomepageLayout);
        }

        /// <summary>
        /// Scenario: When user wants to change the widgets positioning after clicking on the configure button
        /// Expectation: Partial view should display but error occur while retrieving the data
        /// </summary>
        [TestMethod]
        public void GetHomepageWidgetsPositionByUserIdFailTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            var userId = SessionManager.UserId ?? 0;
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.GetHomepageWidgetsPositionByUserId(userId)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetHomepageWidgetsPositionByUserId() as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user wants to change the widgets positioning after clicking on the configure button
        /// Expectation: Partial view should display with widgets according to the rows and column
        /// </summary>
        [TestMethod]
        public void GetHomepageWidgetsPositionByUserIdSuccessTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            var userId = SessionManager.UserId ?? 0;
            var widgetsPosition = GetWidgetsPosition();
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.GetHomepageWidgetsPositionByUserId(userId)).Return(widgetsPosition).IgnoreArguments();

            // Act
            var actual = _target.GetHomepageWidgetsPositionByUserId() as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var widgets = (ICollection<HomepageWidgetPosition>)actual.Data;
            Assert.AreEqual(widgets.Count, widgetsPosition.Count);
            Assert.AreEqual(widgetsPosition.ElementAt(0).WidgetName, widgets.ElementAt(0).WidgetName);
            Assert.AreEqual(widgetsPosition.ElementAt(0).ColumnNumber, widgets.ElementAt(0).ColumnNumber);
            Assert.AreEqual(widgetsPosition.ElementAt(0).RowNumber, widgets.ElementAt(0).RowNumber);
            Assert.AreEqual(widgetsPosition.ElementAt(1).WidgetName, widgets.ElementAt(1).WidgetName);
            Assert.AreEqual(widgetsPosition.ElementAt(1).ColumnNumber, widgets.ElementAt(1).ColumnNumber);
            Assert.AreEqual(widgetsPosition.ElementAt(1).RowNumber, widgets.ElementAt(1).RowNumber);
            Assert.AreEqual(widgetsPosition.ElementAt(2).WidgetName, widgets.ElementAt(2).WidgetName);
            Assert.AreEqual(widgetsPosition.ElementAt(2).ColumnNumber, widgets.ElementAt(2).ColumnNumber);
            Assert.AreEqual(widgetsPosition.ElementAt(2).RowNumber, widgets.ElementAt(2).RowNumber);
        }

        /// <summary>
        /// Scenario: When user wants to save widgets positioning after clicking on the save button by passes null
        /// Expectation: Result be bad request i.e 400
        /// </summary>
        [TestMethod]
        public void SaveWidgetsPositionFailTest()
        {
            // Act
            var actual = _target.SaveWidgetsPosition(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to save widgets positioning after clicking on the save button
        /// Expectation: Result should not be null and return true as JsonResult
        /// </summary>
        [TestMethod]
        public void SaveWidgetsPositionSuccessTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var userId = SessionManager.UserId ?? 0;
            var widgets = GetWidgetsPosition();
            var configureWidgetsPositionRequest = new ConfigureWidgetsPositionRequest
            {
                UserId = userId
            };
            configureWidgetsPositionRequest.HomepageWidgetsPosition.AddRange(widgets);
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.SaveWidgetsPosition(configureWidgetsPositionRequest)).IgnoreArguments();

            // Act
            var actual = _target.SaveWidgetsPosition(widgets) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Get new documents count test
        /// Expectation: Result should be new documents count and datetime.
        /// </summary>
        [TestMethod]
        public void GetNewDocumentsCountTest()
        {
            // Arrange
            var alertDate = new DateTime(2018, 01, 15, 10, 10, 10, DateTimeKind.Unspecified);
            MockAwarenessServiceProxy.Expect(x => x.GetInformationOfNewlyAddedDocuments(null)).Return(new AwarenessNewDocumentsResponse { Count = 10, NewDocumentsSinceDate = alertDate }).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetNewDocumentsCount(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var response = (AwarenessNewDocumentsResponse)actual.Data;
            Assert.AreEqual(10, response.Count);
            Assert.AreEqual(alertDate, response.NewDocumentsSinceDate);
        }

        /// <summary>
        /// Scenario: Get new documents count null test
        /// Expectation: Result should be bad request.
        /// </summary>
        [TestMethod]
        public void GetNewDocumentsCountNullTest()
        {
            // Arrange
            MockAwarenessServiceProxy.Expect(x => x.GetInformationOfNewlyAddedDocuments(null)).Return(null).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetNewDocumentsCount(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user want to add custom link
        /// Expectation: Result should not be null and light box with open in add mode
        /// </summary>
        [TestMethod]
        public void LoadAddCustomLinkLightBoxInAddModeTest()
        {
            //Act
            var actual = _target.LoadAddCustomLinkLightBox(0) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CustomLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(0, viewModel.Id);
            Assert.IsNull(viewModel.Url);
            Assert.IsNull(viewModel.Name);
        }

        /// <summary>
        /// Scenario: When user want to edit custom link
        /// Expectation: Result should not be null and light box with open in edit mode with all the details
        /// </summary>
        [TestMethod]
        public void LoadAddCustomLinkLightBoxInEditModeTest()
        {
            //Arrange
            const long customLinkId = 1;
            const int userId = 114754;
            SessionManager.UserId = userId;
            var customLinkResponse = new CustomLinkResponse { Id = 1, Name = "Bookmark", Url = "http://www.google.com" };
            _mockCustomLinkServiceProxy.Expect(x => x.GetCustomLinkDetail(userId, customLinkId)).Return(customLinkResponse).IgnoreArguments();

            //Act
            var actual = _target.LoadAddCustomLinkLightBox(customLinkId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CustomLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(customLinkResponse.Id, viewModel.Id);
            Assert.AreEqual(customLinkResponse.Url, viewModel.Url);
            Assert.AreEqual(customLinkResponse.Name, viewModel.Name);
        }

        /// <summary>
        /// Scenario: When user logged in the system and no custom links have been saved yet
        /// Expectation: Result should not be null and returns false in json response
        /// </summary>
        [TestMethod]
        public void GetCustomLinksFalseTest()
        {
            //Arrange
            const int userId = 114754;
            SessionManager.UserId = userId;
            _mockCustomLinkServiceProxy.Expect(x => x.GetCustomLinksByUserId(userId)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetCustomLinks();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user logged in the system
        /// Expectation: Result should not be null and returns all the custom links saved by user
        /// </summary>
        [TestMethod]
        public void GetCustomLinksTest()
        {
            //Arrange
            const int userId = 114754;
            SessionManager.UserId = userId;
            _mockCustomLinkServiceProxy.Expect(x => x.GetCustomLinksByUserId(userId)).Return(CustomLinks).IgnoreArguments();

            //Act
            var actual = _target.GetCustomLinks();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
        }

        /// <summary>
        /// Scenario: When user wants to delete the custom link but passes invalid data
        /// Expectation: Result should not be null and returns BadRequest as status code
        /// </summary>
        [TestMethod]
        public void DeleteCustomLinkByIdBadRequestTest()
        {
            //Arrange
            const long customLinkId = 1;
            const string customLinkUrl = "";
            var customLinkRequest = new CustomLinkRequest { Id = customLinkId, CompanyId = 1, Department = "Admin", FunctionArea = "Operations", Name = null, Url = customLinkUrl, UserId = 114754 };
            _mockCustomLinkServiceProxy.Expect(x => x.Delete(customLinkRequest)).Return(ResponseStatus.NotFound).IgnoreArguments();

            //Act
            var actual = _target.DeleteCustomLinkById(customLinkId, customLinkUrl) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to delete the custom link
        /// Expectation: Result should not be null and returns true as status
        /// </summary>
        [TestMethod]
        public void DeleteCustomLinkByIdSuccessTest()
        {
            //Arrange
            const long customLinkId = 1;
            const string customLinkUrl = "http://www.abc.com";
            var customLinkRequest = new CustomLinkRequest { Id = customLinkId, CompanyId = 1, Department = "Admin", FunctionArea = "Operations", Name = null, Url = customLinkUrl, UserId = 114754 };
            _mockCustomLinkServiceProxy.Expect(x => x.Delete(customLinkRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.DeleteCustomLinkById(customLinkId, customLinkUrl) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user save custom link but passes null as argument
        /// Expectation: Result should not be null and returns bad request as status code
        /// </summary>
        [TestMethod]
        public void SaveCustomLinkBadRequestTest()
        {
            //Act
            var actual = _target.SaveCustomLink(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user save custom link but response is null from service
        /// Expectation: Result should not be null and returns bad request as status code
        /// </summary>
        [TestMethod]
        public void SaveCustomLinkNullResponseTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            var customLinkViewModel = new CustomLinkViewModel { Id = 0, FrontEndActionMessageViewModel = null, Name = "Bookmark", Url = "https://www.abc.com" };
            _mockCustomLinkServiceProxy.Expect(x => x.Save(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.SaveCustomLink(customLinkViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user save custom link but passes invalid url
        /// Expectation: Result should not be null and returns error message of CustomLinkUrlInvalidMessage
        /// </summary>
        [TestMethod]
        public void SaveCustomLinkUrlInvalidMessageTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            var customLinkViewModel = new CustomLinkViewModel { Id = 0, FrontEndActionMessageViewModel = null, Name = "Bookmark", Url = "www.abc" };

            //Act
            var actual = _target.SaveCustomLink(customLinkViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CustomLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.CustomLinkUrlInvalidMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: When user save custom link but reaches maximum limit
        /// Expectation: Result should not be null and returns error message of CustomLinkMaximumLimitReachedMessage
        /// </summary>
        [TestMethod]
        public void SaveCustomLinkMaximumLimitReachedTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            var customLinkViewModel = new CustomLinkViewModel { Id = 0, FrontEndActionMessageViewModel = null, Name = "Bookmark", Url = "https://www.abc.com" };
            _mockCustomLinkServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.CustomLinkMaximumLimitReached).IgnoreArguments();

            //Act
            var actual = _target.SaveCustomLink(customLinkViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CustomLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.CustomLinkMaximumLimitReachedMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: When user save custom link but reaches maximum limit
        /// Expectation: Result should not be null and returns true as status
        /// </summary>
        [TestMethod]
        public void SaveCustomLinkSuccessTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            var customLinkViewModel = new CustomLinkViewModel { Id = 0, FrontEndActionMessageViewModel = null, Name = "Bookmark", Url = "https://www.abc.com" };
            _mockCustomLinkServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveCustomLink(customLinkViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
            Assert.AreEqual(FrontEndHomepageSection.CustomLink.ToString(), actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: User tries to get awareness option preview of alter on personal home page.
        /// Expectation: Test method should return awareness options.
        /// </summary>
        [TestMethod]
        public void GetHomepageAwarenessPreviewTest()
        {
            // Arrange
            const int awarenessId = 2;
            MockAwarenessServiceProxy.Expect(x => x.GetPreview(awarenessId, 1)).Return(AwarenessDailyPreview).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetHomepageAwarenessPreview(awarenessId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var homepageAwarenessPreview = jsonToken.GetObject<HomepageAwarenessPreviewViewModel>("response");
            Assert.AreEqual(awarenessId, homepageAwarenessPreview.AwarenessId);
            Assert.AreEqual("13-2-2019", homepageAwarenessPreview.LastEmailSendDate);
            Assert.AreEqual(TextResources.SearchTypeDocumentBrowserWithBron, homepageAwarenessPreview.SearchType);
            Assert.AreEqual("NewsLetter(23-12-2013) (SearchedOn) ", homepageAwarenessPreview.SearchQuery);
            Assert.AreEqual("Test alert 2", homepageAwarenessPreview.Description);
            Assert.AreEqual(TextResources.AlertPreviewDaily, homepageAwarenessPreview.Frequency);
            Assert.AreEqual(TextResources.Group, homepageAwarenessPreview.SharingType);
        }

        /// <summary>
        /// Scenario: User tries to get awareness option preview of alter on personal home page.
        /// Expectation: Test method should return awareness options of intra day alerts.
        /// </summary>
        [TestMethod]
        public void GetAwarenessIntradayPreviewTest()
        {
            // Arrange
            const int awarenessId = 2;
            MockAwarenessServiceProxy.Expect(x => x.GetPreview(awarenessId, 1)).Return(AwarenessIntradayPreview).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetHomepageAwarenessPreview(awarenessId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var homepageAwarenessPreview = jsonToken.GetObject<HomepageAwarenessPreviewViewModel>("response");
            Assert.AreEqual(awarenessId, homepageAwarenessPreview.AwarenessId);
            Assert.AreEqual("13-2-2019", homepageAwarenessPreview.LastEmailSendDate);
            Assert.AreEqual(TextResources.SearchTypeDocumentBrowserWithBron, homepageAwarenessPreview.SearchType);
            Assert.AreEqual("NewsLetter(23-12-2013) (SearchedOn) ", homepageAwarenessPreview.SearchQuery);
            Assert.AreEqual("Test alert 2", homepageAwarenessPreview.Description);
            Assert.AreEqual(TextResources.AlertPreviewByTheDay, homepageAwarenessPreview.Frequency);
            Assert.AreEqual(TextResources.Group, homepageAwarenessPreview.SharingType);
        }

        /// <summary>
        /// Scenario: User tries to get awareness option preview of alter on personal home page.
        /// Expectation: Test method should return awareness options of weekly alerts.
        /// </summary>
        [TestMethod]
        public void GetAwarenessWeeklyPreviewTest()
        {
            // Arrange
            const int awarenessId = 2;
            MockAwarenessServiceProxy.Expect(x => x.GetPreview(awarenessId, 1)).Return(AwarenessWeeklyPreview).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetHomepageAwarenessPreview(awarenessId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var homepageAwarenessPreview = jsonToken.GetObject<HomepageAwarenessPreviewViewModel>("response");
            Assert.AreEqual(awarenessId, homepageAwarenessPreview.AwarenessId);
            Assert.AreEqual("13-2-2019", homepageAwarenessPreview.LastEmailSendDate);
            Assert.AreEqual(TextResources.SearchTypeDocumentBrowserWithBron, homepageAwarenessPreview.SearchType);
            Assert.AreEqual("NewsLetter(23-12-2013) (SearchedOn) ", homepageAwarenessPreview.SearchQuery);
            Assert.AreEqual("Test alert 2", homepageAwarenessPreview.Description);
            Assert.AreEqual(TextResources.AlertPreviewWeekly, homepageAwarenessPreview.Frequency);
            Assert.AreEqual(TextResources.Group, homepageAwarenessPreview.SharingType);
        }


        /// <summary>
        /// Scenario: Test GetHomepageAwarenessPreviewWithNullReturnTest action when user pass parameters which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetHomepageAwarenessPreviewWithNullReturnTest()
        {
            // Arrange
            const int awarenessId = 2;
            MockAwarenessServiceProxy.Expect(x => x.GetPreview(awarenessId, 1)).Return(null).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetHomepageAwarenessPreview(awarenessId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }


        /// <summary>
        /// Scenario: When user want to get knowhow filters but return null as response.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetUserKnowhowFiltersNullTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.GetUserKnowhowFilters(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetUserKnowhowFilters();

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user visit the personal homepage and all the saved and by default filters are visible to the user.
        /// Expectation: Result should not be null and returns all filters (by default and saved by user).
        /// </summary>
        [TestMethod]
        public void GetUserKnowhowFiltersTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.GetUserKnowhowFilters(null)).Return(HomepageKnowhowFilters).IgnoreArguments();

            //Act
            var actual = _target.GetUserKnowhowFilters();

            //Assert
            Assert.IsNotNull(actual);
            var homepageKnowhowFilterGroup = actual.Data as List<HomepageKnowhowFilterGroup>;
            Assert.IsNotNull(homepageKnowhowFilterGroup);
            Assert.AreEqual(2, homepageKnowhowFilterGroup.Count);
            Assert.IsNotNull(homepageKnowhowFilterGroup[0].Filters);
            Assert.AreEqual(2, homepageKnowhowFilterGroup[0].Filters.Count);
            Assert.IsNotNull(homepageKnowhowFilterGroup[1].Filters);
            Assert.AreEqual(0, homepageKnowhowFilterGroup[1].Filters.Count);
        }

        /// <summary>
        /// Scenario: When user want to save more filters to knowhow widget and open lightbox of knowhow filters.
        /// Expectation: Result should not be null and returns partial view for adding filter.
        /// </summary>
        [TestMethod]
        public void LoadAddKnowhowFilterOnPersonalHomepageTest()
        {
            //Act
            var actual = _target.LoadAddKnowhowFilterOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(PartialViewPath.AddKnowhowFilterOnPersonalHomepage, actual.ViewName);
        }

        /// <summary>
        /// Scenario: When user want to expand filters but response is zero.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetKnowhowFiltersFalseTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.GetKnowhowFilters(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetKnowhowFilters("", "");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to expand filters.
        /// Expectation: Result should not be null and returns navigations groups and items.
        /// </summary>
        [TestMethod]
        public void GetKnowhowFiltersTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const string filter = "1|100_Intern|250_Bibliotheek";
            var navigationGroup = new List<KnowhowNavigationGroup>();
            var navigationItemGroup = new KnowhowNavigationGroup { Field = "1|100_Intern|250_Bibliotheek" };
            var navigationItem = new List<KnowhowNavigationItem>
            {
                new KnowhowNavigationItem
                {
                    DisplayText = "Pdf",
                    Value = "2|100_Intern|250_Bibliotheek|250_Pdf"
                },
                new KnowhowNavigationItem
                {
                    DisplayText = "Boek",
                    Value = "2|100_Intern|250_Bibliotheek|250_Boek"
                }
            };
            navigationItemGroup.NavigationItems.AddRange(navigationItem);
            navigationGroup.Add(navigationItemGroup);
            _mockHomepageKnowhowServiceProxy.Expect(x => x.GetKnowhowFilters(null)).Return(navigationGroup).IgnoreArguments();

            //Act
            var actual = _target.GetKnowhowFilters(filter, KnowhowFilterType.InternalContent);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var knowhowNavigationGroups = actual.Data as List<KnowhowNavigationGroup>;
            Assert.IsNotNull(knowhowNavigationGroups);
            Assert.AreEqual(1, knowhowNavigationGroups.Count);
            Assert.IsNotNull(knowhowNavigationGroups[0].NavigationItems);
            Assert.AreEqual(2, knowhowNavigationGroups[0].NavigationItems.Count);
        }

        /// <summary>
        /// Scenario: When user want to save filters to knowhow widget but passes empty as filter.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void SaveKnowhowFilterNullTest()
        {
            //Act
            var actual = _target.SaveKnowhowFilter("", KnowhowFilterType.InternalContent);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to save filters to knowhow widget but filter already exist on the widget.
        /// Expectation: Result should not be null and returns PersonalHomepageKnowhowFilterAlreadyExist as message.
        /// </summary>
        [TestMethod]
        public void SaveKnowhowFilterAlreadyExistTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const string filter = "2|100_Intern|250_Bibliotheek|250_Pdf";
            _mockHomepageKnowhowServiceProxy.Expect(x => x.SaveFilter(null)).Return(ResponseStatus.AlreadyExist).IgnoreArguments();

            //Act
            var actual = _target.SaveKnowhowFilter(filter, "");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(TextResources.PersonalHomepageKnowhowFilterAlreadyExist, actual.Data);
        }

        /// <summary>
        /// Scenario: When user want to save filters to knowhow widget but maximum limit reached to add filter.
        /// Expectation: Result should not be null and returns PersonalHomepageKnowhowFilterMaximumLimitReached as message.
        /// </summary>
        [TestMethod]
        public void SaveKnowhowFilterMaxLimitReachedTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const string filter = "2|100_Intern|250_Bibliotheek|250_Pdf";
            _mockHomepageKnowhowServiceProxy.Expect(x => x.SaveFilter(null)).Return(ResponseStatus.MaxKnowhowFilterReached).IgnoreArguments();

            //Act
            var actual = _target.SaveKnowhowFilter(filter, "");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(TextResources.PersonalHomepageKnowhowFilterMaximumLimitReached, actual.Data);
        }

        /// <summary>
        /// Scenario: When user want to save filters to knowhow widget but failed.
        /// Expectation: Result should not be null and returns false as json data.
        /// </summary>
        [TestMethod]
        public void SaveKnowhowFilterFalseTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const string filter = "2|100_Intern|250_Bibliotheek|250_Pdf";
            _mockHomepageKnowhowServiceProxy.Expect(x => x.SaveFilter(null)).Return("").IgnoreArguments();

            //Act
            var actual = _target.SaveKnowhowFilter(filter, "");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user want to save filters to knowhow widget.
        /// Expectation: Result should not be null and returns true as data.
        /// </summary>
        [TestMethod]
        public void SaveKnowhowFilterSuccessTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const string filter = "2|100_Intern|250_Bibliotheek|250_Pdf";
            _mockHomepageKnowhowServiceProxy.Expect(x => x.SaveFilter(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveKnowhowFilter(filter, "");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: When new document is added into the knowhow but passes zero as filter id.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetNewlyAddedDocumentCountNullTest()
        {
            //Act
            var actual = _target.GetNewlyAddedDocumentCount(0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When new document is added into the knowhow.
        /// Expectation: Result should not be null and returns required data.
        /// </summary>
        [TestMethod]
        public void GetNewlyAddedDocumentCountTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const int filterId = 5;
            var knowhowFilterNewDocumentsResponse = new KnowhowFilterNewDocumentsResponse { Count = 2, NewDocumentsSinceDate = new DateTime(2019, 3, 7, 10, 10, 10, DateTimeKind.Unspecified) };
            _mockHomepageKnowhowServiceProxy.Expect(x => x.GetNewlyAddedDocumentCount(null)).Return(knowhowFilterNewDocumentsResponse).IgnoreArguments();

            //Act
            var actual = _target.GetNewlyAddedDocumentCount(filterId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as KnowhowFilterNewDocumentsResponse;
            Assert.IsNotNull(response);
            Assert.AreEqual(2, response.Count);
            Assert.AreEqual(new DateTime(2019, 3, 7, 10, 10, 10, DateTimeKind.Unspecified), response.NewDocumentsSinceDate);
        }

        /// <summary>
        /// Scenario: When user want to delete the knowhow filter and passes zero as filter id.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void DeleteKnowhowFilterNullTest()
        {
            //Act
            var actual = _target.DeleteKnowhowFilter(0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to delete the knowhow filter.
        /// Expectation: Result should not be null and return true.
        /// </summary>
        [TestMethod]
        public void DeleteKnowhowFilterTrueTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const int filterId = 5;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.DeleteFilter(null)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.DeleteKnowhowFilter(filterId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: When user want to delete the knowhow filter but failed due to some reasons.
        /// Expectation: Result should not be null and return false.
        /// </summary>
        [TestMethod]
        public void DeleteKnowhowFilterFalseTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const int filterId = 5;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.DeleteFilter(null)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.DeleteKnowhowFilter(filterId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user click on the filter from knowhow widget and its visited date is to be update but passes zero as filter id.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void UpdateVisitedDateNullTest()
        {
            //Act
            var actual = _target.UpdateVisitedDate(0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user click on the filter from knowhow widget and its visited date is to be update but failed due to some reasons.
        /// Expectation: Result should be null and returns false as data.
        /// </summary>
        [TestMethod]
        public void UpdateVisitedDateFalseTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const int filterId = 5;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.UpdateVisitedDate(null)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.UpdateVisitedDate(filterId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user click on the filter from knowhow widget and its visited date is to be update.
        /// Expectation: Result should not be null and return true as data.
        /// </summary>
        [TestMethod]
        public void UpdateVisitedDateTrueTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const int filterId = 5;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.UpdateVisitedDate(null)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.UpdateVisitedDate(filterId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: When user click on the preview of filter from knowhow widget and passes zero as filter id.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetTotalDocumentCountByFilterNullTest()
        {
            //Act
            var actual = _target.GetTotalDocumentCountByFilter(0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user click on the preview of filter from knowhow widget.
        /// Expectation: Result should not be null and return the total number of documents.
        /// </summary>
        [TestMethod]
        public void GetTotalDocumentCountByFilterTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            const int filterId = 5;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.GetTotalDocumentCountByFilter(null)).Return(5).IgnoreArguments();

            //Act
            var actual = _target.GetTotalDocumentCountByFilter(filterId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(5, actual.Data);
        }

        /// <summary>
        /// Updates the last search date of source.
        /// </summary>
        [TestMethod]
        public void UpdateLastSearchDateTest()
        {
            //Arrange
            const string source = "AB";
            MockHomepageSourceServiceProxy.UpdateLastSearchDate(new VisitedSourceUpdateRequest());

            //Act
            var actual = _target.UpdateLastSearchDate(source);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: User change pinned catalog on personal home page.
        /// Expectation: Selected value should be modified on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCatalogOnPersonalHomepageWithSuccessStatusTest()
        {
            // Arrange
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.ChangePinnedCatalogStatusOfPersonalHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedCatalogStatusOfPersonalHomepage("123", true) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: User change pinned catalog on personal home page with max limit reach.
        /// Expectation: Selected value should not be changed on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCatalogOnPersonalHomepageWithMaxLimitReachStatusTest()
        {
            // Arrange
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.ChangePinnedCatalogStatusOfPersonalHomepage(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedCatalogStatusOfPersonalHomepage("123", true) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Changes the pinned catalog on personal homepage with not found status test.
        /// Expectation: Response will be not found
        /// </summary>
        [TestMethod]
        public void ChangePinnedCatalogOnPersonalHomepageWithNotFoundStatusTest()
        {
            // Arrange
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.ChangePinnedCatalogStatusOfPersonalHomepage(null)).Return(ResponseStatus.NotFound).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedCatalogStatusOfPersonalHomepage("123", true) as JsonResult;

            //Assert
            Assert.IsNull(actual, "Result should  be null");
        }

        /// <summary>
        /// Scenario: When user clicks on home page.
        /// Expectation: New homepage view displays added catalogs
        /// </summary>
        [TestMethod]
        public void GetCatalogListForHomepageTest()
        {
            // Arrange
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.GetCatalogsForHomepage(null)).Return(HomepageCatalogResponses).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            // Act
            var actual = _target.GetCatalogListForHomepage();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: When user clicks on new home page.
        /// Expectation: No catalogs displayed on homepage view
        /// </summary>
        [TestMethod]
        public void GetCatalogListForHomepageMethodWithNotAddedAnySourceTest()
        {
            // Arrange
            MockHomepageLibraryCatalogServiceProxy.Expect(x => x.GetCatalogsForHomepage(null)).Return(null).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            // Act
            var actual = _target.GetCatalogListForHomepage();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test Index action when new user not allow to auto launch info panel tour
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexAllowInfoPanelAutoLaunchTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockUserPreferencesServiceProxy.Expect(x => x.GetWidgetsOnPhpList(1)).Return(UserPreferenceResponse);
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.GetHomepageWidgetsPositionByUserId(1)).Return(GetWidgetsPosition()).IgnoreArguments();
            _mockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.InfoPanel)).Return(true);
            MockFeature.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = (PersonalHomeViewModel)actual.Model;
            Assert.AreEqual(false, model.AutoLaunchMainPageTour);
            Assert.AreEqual(false, model.AutoLaunchSearchTour);
            Assert.AreEqual(false, model.AutoLaunchPersonalHomepageTour);
            Assert.AreEqual(true, model.AutoLaunchInfoPanelTour);
        }

        /// <summary>
        /// Scenario: Test GetNewSourceDocumentsCountTest action to get new document count
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetNewSourceDocumentsCountTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new SourceNewDocumentsRequest
            {
                UserId = 1,
                TitleId = 141,
                DisplayCode = "Rechtspraak.nl"
            };
            MockHomepageSourceServiceProxy.Expect(x => x.GetNewSourceDocumentsCount(request)).Return(SourceNewDocumentsResponse).IgnoreArguments();

            //Act
            var actual = _target.GetNewSourceDocumentsCount(141, "Rechtspraak.nl") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var documentResponse = actual.Data as SourceNewDocumentsResponse;
            Assert.IsNotNull(documentResponse);
            Assert.AreEqual(20, documentResponse.Count);
        }

        /// <summary>
        /// Scenario: Test GetNewSourceDocumentsCountTest action to get new document count with null test
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetNewSourceDocumentsCountNullTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new SourceNewDocumentsRequest
            {
                UserId = 1,
                TitleId = 141,
                DisplayCode = "Ambulancezorg"
            };
            MockHomepageSourceServiceProxy.Expect(x => x.GetNewSourceDocumentsCount(request)).Return(null);

            //Act
            var actual = _target.GetNewSourceDocumentsCount(141, "Ambulancezorg") as JsonResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test Index action for auto trigger academic bookshop basic tour on php
        /// Expectation: Result should not be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexAllowAcademicBookshopBasicTourAutoLaunchTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            SessionManager.CompanyType = CompanyType.University;
            MockUserPreferencesServiceProxy.Expect(x => x.GetWidgetsOnPhpList(1)).Return(UserPreferenceResponse);
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.GetHomepageWidgetsPositionByUserId(1)).Return(GetWidgetsPosition()).IgnoreArguments();
            _mockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.AcademicBookshopBasic)).Return(true);

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = (PersonalHomeViewModel)actual.Model;
            Assert.AreEqual(false, model.AutoLaunchMainPageTour);
            Assert.AreEqual(false, model.AutoLaunchSearchTour);
            Assert.AreEqual(false, model.AutoLaunchPersonalHomepageTour);
            Assert.AreEqual(true, model.AutoLaunchAcademicBookshopBasicTour);
        }

        /// <summary>
        /// Scenario: Test "SaveDeleteRssFeedOfPersonalHomepage" method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteRssFeedOfPersonalHomepageTest()
        {
            //Arrange
            MockRssServiceProxy.Expect(x => x.Delete(new HomepageRssFeedDeleteRequest())).IgnoreArguments().Return(ResponseStatus.Success);

            //Act
            var actual = _target.SaveDeleteRssFeedOfPersonalHomepage(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test "SaveDeleteRssFeedOfPersonalHomepage" method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteRssFeedOfPersonalHomepageBadResponseTest()
        {
            //Arrange
            MockRssServiceProxy.Expect(x => x.Delete(new HomepageRssFeedDeleteRequest())).IgnoreArguments().Return(ResponseStatus.Invalid);

            //Act
            var actual = _target.SaveDeleteRssFeedOfPersonalHomepage(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of recently opened documents. 
        /// Expectation: Recently opened list should not be null .
        /// </summary>
        [TestMethod]
        public void GetRecentlyOpenedDocumentsTest()
        {
            // Arrange
            SessionManager.UserId = 1;
            _mockRecentlyOpenedDocumentsProviderServiceProxy.Expect(x => x.GetRecentlyOpenedDocuments(0)).Return(RecentlyOpenedDocumentsResponse).IgnoreArguments();

            // Act
            var actual = _target.GetRecentlyOpenedDocuments();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var openedDocuments = jsonToken.GetObject<HomepageRecentlyOpenedDocumentsResponse>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.IsNotNull(openedDocuments, "Open documents list should not be null");
            Assert.AreEqual(3, openedDocuments.Documents.Count, "Invalid count");
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of recently opened documents.   
        /// Expectation: Recently opened list should not be null .
        /// </summary>
        [TestMethod]
        public void RecentlyOpenedDocumentsTest()
        {
            // Arrange
            SessionManager.UserId = 1;
            _mockRecentlyOpenedDocumentsProviderServiceProxy.Expect(x => x.GetRecentlyOpenedDocuments(0)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetRecentlyOpenedDocuments();

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When new document is added into the knowhow but total count is null
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetNewlyAddedDocumentCountWhenDocumentCountNullTest()
        {
            //Arrange
            const int filterId = 5;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.GetNewlyAddedDocumentCount(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetNewlyAddedDocumentCount(filterId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user click on the preview of filter from knowhow widget and total document count is zero
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetTotalDocumentCountByFilterWhenNoCountTest()
        {
            //Arrange
            const int filterId = 5;
            _mockHomepageKnowhowServiceProxy.Expect(x => x.GetTotalDocumentCountByFilter(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetTotalDocumentCountByFilter(filterId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user wants to delete the custom link but passes invalid data
        /// Expectation: Result should be null and returns false as status
        /// </summary>
        [TestMethod]
        public void DeleteCustomLinkByIdFailureTest()
        {
            //Arrange
            const long customLinkId = 1;
            const string customLinkUrl = "http://www.abc.com";
            _mockCustomLinkServiceProxy.Expect(x => x.Delete(null)).Return(ResponseStatus.Failure).IgnoreArguments();

            //Act
            var actual = _target.DeleteCustomLinkById(customLinkId, customLinkUrl) as JsonResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: User change pinned source on personal home page with not found status
        /// Expectation: Selected value should not be changed on personal home page.
        /// </summary>
        [TestMethod]
        public void ChangePinnedSourceOnPersonalHomepageWithNotFoundStatusTest()
        {
            // Arrange
            MockHomepageSourceServiceProxy.Expect(x => x.ChangePinnedSourceStatusOfPersonalHomepage(null)).Return(ResponseStatus.NotFound).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.ChangePinnedSourceStatusOfPersonalHomepage(1, true) as JsonResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test Index action for auto trigger justi bot tour on php
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexAllowJustiBotTourAutoLaunchTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockUserPreferencesServiceProxy.Expect(x => x.GetWidgetsOnPhpList(1)).Return(UserPreferenceResponse);
            _mockHomepageWidgetPositionServiceProxy.Expect(x => x.GetHomepageWidgetsPositionByUserId(1)).Return(GetWidgetsPosition()).IgnoreArguments();
            _mockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.JustiBot)).Return(true);
            MockFeature.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = (PersonalHomeViewModel)actual.Model;
            Assert.AreEqual(false, model.AutoLaunchMainPageTour);
            Assert.AreEqual(false, model.AutoLaunchSearchTour);
            Assert.AreEqual(false, model.AutoLaunchPersonalHomepageTour);
            Assert.AreEqual(false, model.AutoLaunchInfoPanelTour);
            Assert.AreEqual(false, model.AutoLaunchAcademicBookshopBasicTour);
            Assert.AreEqual(true, model.AutoLaunchJustiBotTour);
        }

        /// <summary>
        /// Scenario: Test GetHomepageAwarenessPreview method when alert search info contains dossier
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetHomepageAwarenessPreviewWithDossierSearchInfoTest()
        {
            // Arrange
            const int awarenessId = 2;
            var awarenessPreview = AwarenessDailyPreview;
            awarenessPreview.AlertSearchInformation.Clear();
            awarenessPreview.AlertSearchInformation.AddRange(AwarenessInfoForDossier);
            MockAwarenessServiceProxy.Expect(x => x.GetPreview(awarenessId, 1)).Return(awarenessPreview).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetHomepageAwarenessPreview(awarenessId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var homepageAwarenessPreview = jsonToken.GetObject<HomepageAwarenessPreviewViewModel>("response");
            Assert.AreEqual(awarenessId, homepageAwarenessPreview.AwarenessId);
            Assert.AreEqual("13-2-2019", homepageAwarenessPreview.LastEmailSendDate);
            Assert.AreEqual(TextResources.SearchTypeDocumentBrowserWithBron, homepageAwarenessPreview.SearchType);
            Assert.AreEqual("Test Dossier (dossier) ", homepageAwarenessPreview.SearchQuery);
            Assert.AreEqual("Test alert 2", homepageAwarenessPreview.Description);
            Assert.AreEqual(TextResources.AlertPreviewDaily, homepageAwarenessPreview.Frequency);
            Assert.AreEqual(TextResources.Group, homepageAwarenessPreview.SharingType);
        }

        /// <summary>
        /// Scenario: Test GetHomepageAwarenessPreview method when alert search info contains source
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetHomepageAwarenessPreviewWithSourceSearchInfoTest()
        {
            // Arrange
            const int awarenessId = 2;
            var awarenessPreview = AwarenessDailyPreview;
            awarenessPreview.AlertSearchInformation.Clear();
            awarenessPreview.AlertSearchInformation.AddRange(AwarenessInfoForSources);
            MockAwarenessServiceProxy.Expect(x => x.GetPreview(awarenessId, 1)).Return(awarenessPreview).IgnoreArguments();
            ArrangeSessionData();

            // Act
            var actual = _target.GetHomepageAwarenessPreview(awarenessId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            var homepageAwarenessPreview = jsonToken.GetObject<HomepageAwarenessPreviewViewModel>("response");
            Assert.AreEqual(awarenessId, homepageAwarenessPreview.AwarenessId);
            Assert.AreEqual("13-2-2019", homepageAwarenessPreview.LastEmailSendDate);
            Assert.AreEqual(TextResources.SearchTypeDocumentBrowserWithBron, homepageAwarenessPreview.SearchType);
            Assert.AreEqual("Accountantspraktijk (Sources) ", homepageAwarenessPreview.SearchQuery);
            Assert.AreEqual("Test alert 2", homepageAwarenessPreview.Description);
            Assert.AreEqual(TextResources.AlertPreviewDaily, homepageAwarenessPreview.Frequency);
            Assert.AreEqual(TextResources.Group, homepageAwarenessPreview.SharingType);
        }

        /// <summary>
        /// Scenario: Test method LoadAddCustomFilterOnPersonalHomepage when filter length is grater than max length.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadAddCustomFilterWithMaxLengthOnPersonalHomepageTest()
        {
            // Arrange
            var expectedResponse = AddCustomFilterToHomepageResponse;
            expectedResponse.AddToHomepageCustomFilters.ElementAt(0).MainFilters.Clear();
            expectedResponse.AddToHomepageCustomFilters.ElementAt(0).MainFilters.Add("Custom filter for Pension rights upon Divorce case after 2001 Diversion and wolters kluwer Publications");
            _mockCustomFilterWidgetManagerServiceProxy.Expect(x => x.GetAddToHomepageCustomFilters(0, 0)).Return(expectedResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadAddCustomFilterOnPersonalHomepage() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as List<AddCustomFilterOnPersonalHomepageViewModel>;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.Count, viewModel.Count);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(0).Name, viewModel[0].Name);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(1).Name, viewModel[1].Name);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(0).MainFilters.Count, viewModel[0].CustomFilterInfo.Count);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(2).Name, viewModel[2].Name);
            Assert.AreEqual(expectedResponse.AddToHomepageCustomFilters.ElementAt(1).AdvancePreSelectionFilters.Count, viewModel[1].CustomFilterInfo.Count);
            Assert.IsTrue(expectedResponse.AddToHomepageCustomFilters.ElementAt(0).MainFilters.ElementAt(0).Length > 100);
        }

        #endregion

        #region Common Function

        /// <summary>
        /// Arranges the bronnen data.
        /// </summary>
        private static void ArrangeSessionData()
        {
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserDepartment = TestUserData.Department;
            SessionManager.UserFunctionArea = TestUserData.FunctionArea;
        }

        /// <summary>
        /// Arranges the source session data.
        /// </summary>
        private static void ArrangeSourceSessionData()
        {
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
        }

        /// <summary>
        /// Gets the homepage custom filter response data.
        /// </summary>
        /// <value>
        /// The homepage custom filter response data.
        /// </value>
        private static HomepageCustomFilterResponse HomepageCustomFilterResponseData
        {
            get
            {
                var pinnedCustomFilters = GetPinnedCustomFilters();
                var unpinnedCustomFilters = GetUnpinnedCustomFilters();

                var homepageCustomFilterResponse = new HomepageCustomFilterResponse();
                homepageCustomFilterResponse.PinnedCustomFilters.AddRange(pinnedCustomFilters);
                homepageCustomFilterResponse.UnpinnedCustomFilters.AddRange(unpinnedCustomFilters);
                return homepageCustomFilterResponse;
            }
        }

        private static List<HomepageCustomFilterItem> GetPinnedCustomFilters()
        {
            var pinnedCustomFilters = new List<HomepageCustomFilterItem>();

            var customFilter1 = new HomepageCustomFilterItem
            {
                AwarenessId = 649,
                CustomFilterUserId = 113720,
                Description = "New test",
                FilterPath = null,
                HomepageAwarenessId = 3183,
                IsDeleted = false,
                IsPinned = true,
                IsPreSelectionProfileShared = true,
                Name = "Custom-filter1",
                SearchQuery = new List<string> { "kip art 3" },
                SharingType = "2502"
            };
            pinnedCustomFilters.Add(customFilter1);

            var customFilter2 = new HomepageCustomFilterItem
            {
                AwarenessId = 696,
                CustomFilterUserId = 114075,
                Description = "Latest test",
                FilterPath = new List<string> { "Nederland/Toezichthouders > ACM" },
                HomepageAwarenessId = 3168,
                IsDeleted = false,
                IsPinned = true,
                IsPreSelectionProfileShared = true,
                Name = "Custom-filter2",
                SearchQuery = null,
                SharingType = "2504"
            };
            pinnedCustomFilters.Add(customFilter2);

            return pinnedCustomFilters;
        }

        private static List<HomepageCustomFilterItem> GetUnpinnedCustomFilters()
        {
            var unpinnedCustomFilters = new List<HomepageCustomFilterItem>();

            var customFilter1 = new HomepageCustomFilterItem
            {
                AwarenessId = 697,
                CustomFilterUserId = 114075,
                Description = "",
                FilterPath = new List<string> { "Nederland/Officiële publicaties" },
                HomepageAwarenessId = 3171,
                IsDeleted = false,
                IsPinned = false,
                IsPreSelectionProfileShared = false,
                Name = "Custom-filter3",
                SearchQuery = null,
                SharingType = "2504"
            };
            unpinnedCustomFilters.Add(customFilter1);

            return unpinnedCustomFilters;
        }

        /// <summary>
        /// Gets the widgets position.
        /// </summary>
        /// <returns>Returns the widgets and their position with respect to rows and columns</returns>
        private static ICollection<HomepageWidgetPosition> GetWidgetsPosition()
        {
            return new List<HomepageWidgetPosition>
            {
                new HomepageWidgetPosition {WidgetName = HomepageWidget.LatestSearches, RowNumber = 1, ColumnNumber = 1},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Sources, RowNumber = 1, ColumnNumber = 2},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.News, RowNumber = 1, ColumnNumber = 3},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Dossiers, RowNumber = 2, ColumnNumber = 1},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Knowhow, RowNumber = 2, ColumnNumber = 2},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Alerts, RowNumber = 2, ColumnNumber = 3},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.CustomFilters, RowNumber = 3, ColumnNumber = 1},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Rss, RowNumber = 3, ColumnNumber = 2}
            };
        }

        /// <summary>
        /// Gets the RSS feed with invalid URL.
        /// </summary>
        /// <value>
        /// The RSS feed with invalid URL.
        /// </value>
        public static AddRssFeedOnPersonalHomepageViewModel RssFeedWithInvalidUrl
        {
            get
            {
                var viewModel = new AddRssFeedOnPersonalHomepageViewModel
                {
                    FeedUrl = "httpdf://www.asp.net/rss/spotlight",
                    MaxFeed = 5,
                    Id = 0,
                    Name = "Rss Name"
                };
                return viewModel;
            }
        }

        /// <summary>
        /// Gets the RSS feed with space in URL.
        /// </summary>
        /// <value>
        /// The RSS feed with space in URL.
        /// </value>
        public static AddRssFeedOnPersonalHomepageViewModel RssFeedWithSpaceInUrl
        {
            get
            {
                var viewModel = new AddRssFeedOnPersonalHomepageViewModel
                {
                    FeedUrl = "http://rss.narcis.nl/rss?query=((Law OR \"jur * \" OR \"privacy * \" OR \"competition * \" OR IPR OR Insolvency) AND ((untokenized.genre exact doctoralthesis) and (untokenized.collection exact publication)))&querylabel=Law or jur* or privacy* or competition* or IPR or Insolvency &&x-rss-profile=narcis&preflang=nl",
                    MaxFeed = 5,
                    Id = 0,
                    Name = "Rss Test"
                };
                return viewModel;
            }
        }

        /// <summary>
        /// Gets the custom links.
        /// </summary>
        /// <value>
        /// The custom links.
        /// </value>
        private static ICollection<CustomLinkResponse> CustomLinks
        {
            get
            {
                return new List<CustomLinkResponse>
                {
                    new CustomLinkResponse {Id = 1, Name = "Bookmark", Url = "http://www.google.com"},
                    new CustomLinkResponse {Id = 1, Name = "Bookmark2", Url = "http://www.abc.com"}
                };
            }
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the homepage suggestions.
        /// </summary>
        /// <value>
        /// The homepage suggestions.
        /// </value>
        public static ICollection<HomepageSuggestion> HomepageSuggestions
        {
            get
            {
                var responseItems = new List<HomepageSuggestion>();
                var homePageSuggestion = new HomepageSuggestion
                {
                    SearchText = "recht",
                    Timestamp = Convert.ToDateTime("4/3/2015 2:09:31 PM", CultureInfo.InvariantCulture)
                };
                responseItems.Add(homePageSuggestion);
                homePageSuggestion = new HomepageSuggestion
                {
                    SearchText = "*",
                    Timestamp = Convert.ToDateTime("3/27/2015 6:49:34 PM", CultureInfo.InvariantCulture)
                };
                responseItems.Add(homePageSuggestion);
                homePageSuggestion = new HomepageSuggestion
                {
                    SearchText = "fiscall memo 1",
                    Timestamp = Convert.ToDateTime("3/27/2015 6:11:47 PM", CultureInfo.InvariantCulture)
                };
                responseItems.Add(homePageSuggestion);
                return responseItems;
            }
        }


        /// <summary>
        /// Gets the awareness daily preview.
        /// </summary>
        /// <value>
        /// The awareness daily preview.
        /// </value>
        private static HomepageAwarenessPreview AwarenessDailyPreview
        {
            get
            {
                var homepageAwarenessPreview = new HomepageAwarenessPreview
                {
                    AwarenessId = 2,
                    Description = "Test alert 2",
                    SharingType = 2502,
                    SearchType = LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron,
                    Frequency = AlertFrequency.Daily,
                    LastAlertSentDate = new DateTime(2019, 02, 13, 1, 2, 3, DateTimeKind.Unspecified)
                };
                homepageAwarenessPreview.AlertSearchInformation.AddRange(AwarenessInfo);
                homepageAwarenessPreview.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
                return homepageAwarenessPreview;
            }
        }

        /// <summary>
        /// Gets the awareness intra day preview.
        /// </summary>
        /// <value>
        /// The awareness intra day preview.
        /// </value>
        private static HomepageAwarenessPreview AwarenessIntradayPreview
        {
            get
            {
                var homepageAwarenessPreview = new HomepageAwarenessPreview
                {
                    AwarenessId = 2,
                    Description = "Test alert 2",
                    SharingType = 2502,
                    SearchType = LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron,
                    Frequency = AlertFrequency.Intraday,
                    LastAlertSentDate = new DateTime(2019, 02, 13, 1, 2, 3, DateTimeKind.Unspecified)
                };
                homepageAwarenessPreview.AlertSearchInformation.AddRange(AwarenessInfo);
                homepageAwarenessPreview.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
                return homepageAwarenessPreview;
            }
        }

        /// <summary>
        /// Gets the awareness weekly preview.
        /// </summary>
        /// <value>
        /// The awareness weekly preview.
        /// </value>
        private static HomepageAwarenessPreview AwarenessWeeklyPreview
        {
            get
            {
                var homepageAwarenessPreview = new HomepageAwarenessPreview
                {
                    AwarenessId = 2,
                    Description = "Test alert 2",
                    SharingType = 2502,
                    SearchType = LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron,
                    Frequency = AlertFrequency.Weekly,
                    LastAlertSentDate = new DateTime(2019, 02, 13, 1, 2, 3, DateTimeKind.Unspecified)
                };
                homepageAwarenessPreview.AlertSearchInformation.AddRange(AwarenessInfo);
                homepageAwarenessPreview.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
                return homepageAwarenessPreview;
            }
        }


        /// <summary>
        /// Gets the homepage knowhow filters.
        /// </summary>
        /// <value>
        /// The homepage knowhow filters.
        /// </value>
        private static ICollection<HomepageKnowhowFilterGroup> HomepageKnowhowFilters
        {
            get
            {
                var homepageKnowHowFilterGroups = new List<HomepageKnowhowFilterGroup>
                {
                    new HomepageKnowhowFilterGroup
                    {
                        Title = "Bibliotheek",
                        Value = "SourceHf:1|100_Intern|250_Bibliotheek"
                    },
                    new HomepageKnowhowFilterGroup
                    {
                        Title = "Catalogue",
                        Value = "SourceHf:1|100_Intern|250_Catalogue"
                    }
                };
                var homepageKnowhowFilter = new List<HomepageKnowhowFilter>
                {
                    new HomepageKnowhowFilter
                    {
                        Id = 14, Title = "Boek", Value = "SourceHf:2|100_Intern|250_Bibliotheek|250_Boek"
                    },
                    new HomepageKnowhowFilter
                    {
                        Id = 15, Title = "Pdf", Value = "SourceHf:2|100_Intern|250_Bibliotheek|250_Pdf"
                    }
                };
                homepageKnowHowFilterGroups[0].Filters.AddRange(homepageKnowhowFilter);
                return homepageKnowHowFilterGroups;
            }
        }

        /// <summary>
        /// Gets the homepage catalog responses.
        /// </summary>
        /// <value>
        /// The homepage catalog responses.
        /// </value>
        private static List<HomepageCatalogResponse> HomepageCatalogResponses
        {
            get
            {
                var responseItems = new List<HomepageCatalogResponse>();
                var homepageCatalogResponse = new HomepageCatalogResponse
                {
                    Publisher = "Diversen",
                    Title = "Catalog",
                    IsPinned = true,
                    DocumentType = "Websites"
                };
                responseItems.Add(homepageCatalogResponse);
                responseItems.Add(homepageCatalogResponse);
                return responseItems;
            }
        }

        /// <summary>
        /// Gets the source new documents response.
        /// </summary>
        /// <value>
        /// The source new documents response.
        /// </value>
        private static SourceNewDocumentsResponse SourceNewDocumentsResponse
        {
            get
            {
                return new SourceNewDocumentsResponse
                {
                    Count = 20,
                    NewDocumentsSinceDate = new DateTime(2022, 01, 01, 00, 00, 00, DateTimeKind.Unspecified)
                };
            }
        }

        /// <summary>
        /// Gets the recently opened documents response.
        /// </summary>
        /// <value>
        /// The recently opened documents response.
        /// </value>
        private static HomepageRecentlyOpenedDocumentsResponse RecentlyOpenedDocumentsResponse
        {
            get
            {
                List<RecentlyOpenedDocument> recentlyOpenedDocuments = new List<RecentlyOpenedDocument>()
                {
                    new RecentlyOpenedDocument {DocumentId = "15294107", Title = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"},
                    new RecentlyOpenedDocument {DocumentId = "15594160", Title = "Belastingwetten - pocketeditie 2018 - druk: 1"},
                    new RecentlyOpenedDocument {DocumentId = "15594162", Title = "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990"},
                };
                var responseItems = recentlyOpenedDocuments;
                var response = new HomepageRecentlyOpenedDocumentsResponse();
                response.Documents.AddRange(responseItems);
                return response;
            }
        }

        #endregion
    }
}