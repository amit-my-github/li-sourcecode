using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.Search;
using LI.WebApi.Controllers.Version1.Search;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Implementation.Search;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.WebApi.Test.Implementation.Search
{
    /// <summary>
    /// Sources service test class
    /// </summary>
    [TestClass]
    public class SourcesServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourcesService _target;

        /// <summary>
        /// The source service proxy mock
        /// </summary>
        private Mock<ISourceServiceProxy> _mockSourceServiceProxy;

        /// <summary>
        /// The mock logging service proxy
        /// </summary>
        private Mock<ILoggingServiceProxy> _mockLoggingServiceProxy;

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
            _mockSourceServiceProxy = new Mock<ISourceServiceProxy>();
            _mockSourceServiceProxy.SetupAllProperties();
            _mockLoggingServiceProxy = new Mock<ILoggingServiceProxy>();
            _mockLoggingServiceProxy.SetupAllProperties();

            var controller = new SourcesV1Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "sources", new Uri("https://localhost/LIWebApi/sources"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            apiControllerMockup.Set();
            _target = new SourcesService(_mockSourceServiceProxy.Object, _mockLoggingServiceProxy.Object) { Controller = controller };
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
        /// Scenario: Test "GetSources" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourcesTest()
        {
            //Arrange
            var response = SourceListResponseData;
            _mockSourceServiceProxy.Setup(x => x.PerformSearch(It.IsAny<SourceListRequest>())).Returns(response);
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.GetSources(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
            Assert.AreEqual(response.Sources.Count, actual.Sources.Count);
            Assert.AreEqual(response.Navigation.Count, actual.NavigationGroups.Count);
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GetSources" method with Series navigation group feature
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourcesWithSeriesNavigationGroupTest()
        {
            //Arrange
            var response = SourceListResponseData;
            response.Navigation.Add(SeriesNavigationGroup);
            _mockSourceServiceProxy.Setup(x => x.PerformSearch(It.IsAny<SourceListRequest>())).Returns(response);
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.GetSources(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
            Assert.AreEqual(response.Sources.Count, actual.Sources.Count);
            Assert.AreEqual(response.Navigation.Count, actual.NavigationGroups.Count);
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GetSources" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourcesWithSearchTextTest()
        {
            //Arrange
            var response = SourceListResponseData;
            _mockSourceServiceProxy.Setup(x => x.PerformSearch(It.IsAny<SourceListRequest>())).Returns(response);
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.GetSources(new Models.Version1.Search.Source.SourceListRequest { Q = "recht" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Count, actual.Count);
            Assert.AreEqual(response.Sources.Count, actual.Sources.Count);
            Assert.AreEqual(response.Navigation.Count, actual.NavigationGroups.Count);
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GetSources" method when no sources available
        /// Expectation: Result should be empty.
        /// </summary>
        [TestMethod]
        public void GetSourcesWithNoResponseTest()
        {
            //Arrange
            _mockSourceServiceProxy.Setup(x => x.PerformSearch(It.IsAny<SourceListRequest>()));

            //Act
            var actual = _target.GetSources(new Models.Version1.Search.Source.SourceListRequest { Q = "recht" });

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSource" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourceTest()
        {
            //Arrange
            var response = SourcePreviewResponseData;
            _mockSourceServiceProxy.Setup(x => x.GetPreview(It.IsAny<SourcePreviewRequest>())).Returns(response);

            //Act
            var actual = _target.GetSource("Accountantspraktijk");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Title, actual.Title);
            Assert.AreEqual(response.DisplayCode, actual.DisplayCode);
            Assert.AreEqual(response.PublicationEnd, actual.PublicationEnd);
            Assert.AreEqual(response.PublicationStart, actual.PublicationStart);
            Assert.AreEqual(response.Publisher, actual.Publisher);
            Assert.AreEqual(response.FormattedIssueNumber, actual.IssueNumber);
            Assert.AreEqual(response.FormattedPublicationDate, actual.PublicationDate);
            Assert.AreEqual(response.LawAreas.Count, actual.LawAreas.Count);
            Assert.AreEqual(response.HierarchyBreadcrumb.Count, actual.HierarchyBreadcrumb.Count);
        }

        /// <summary>
        /// Scenario: Test "GetSources" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSourcesWithLibraryCatalogTest()
        {
            //Arrange
            _mockSourceServiceProxy.Setup(x => x.PerformSearch(It.IsAny<SourceListRequest>())).Returns(LibraryCatalogSourceListResponseData);
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.GetSources(new Models.Version1.Search.Source.SourceListRequest { Fq = new List<string> { "Source:LI Catalogus" } });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(LibraryCatalogSourceListResponseData.Count, actual.Count);
            Assert.AreEqual(LibraryCatalogSourceListResponseData.Sources.Count, actual.Sources.Count);
            Assert.AreEqual("1424878", LibraryCatalogSourceListResponseData.Sources.FirstOrDefault()?.DisplayCode);
            Assert.AreEqual("LI Catalogus", LibraryCatalogSourceListResponseData.Sources.LastOrDefault()?.DisplayCode);
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.AtLeastOnce);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the source preview response data.
        /// </summary>
        /// <value>
        /// The source preview response data.
        /// </value>
        private static SourcePreviewResponse SourcePreviewResponseData
        {
            get
            {
                return new SourcePreviewResponse
                {
                    Id = 1258,
                    Title = "Accountantspraktijk",
                    DisplayCode = "Accountantspraktijk",
                    Publisher = "SDU (NDFR)",
                    PublicationStart = "2004",
                    PublicationEnd = "2007",
                    Summary = null,
                    FormattedIssueNumber = "2007/08",
                    FormattedPublicationDate = "01-12-2007",
                    LawAreas = new List<string> { "Belastingrecht" },
                    HierarchyBreadcrumb = new List<string> { "Tijdschriften", "Accountantspraktijk" }
                };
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
        private static List<NavigationGroup> SourceNavigationList
        {
            get
            {
                return new List<NavigationGroup>
                    {
                        new NavigationGroup
                            {
                                Field = "Publisher",
                                NavigationItems = new List<NavigationItem>
                                    {
                                        new NavigationItem
                                            {
                                                Count = 2,
                                                DisplayText = "BJu",
                                                Value = "BJu"
                                            }
                                    }
                            },
                            new NavigationGroup
                            {
                                Field = "Source_HF",
                                NavigationItems = new List<NavigationItem>
                                    {
                                        new NavigationItem
                                            {
                                                Count = 1,
                                                DisplayText = "Legal Intelligence",
                                                Value = "0|100_Intern"
                                            }
                                    }
                            }
                            ,
                            new NavigationGroup
                            {
                                Field = "LawArea",
                                NavigationItems = new List<NavigationItem>
                                    {
                                        new NavigationItem
                                            {
                                                Count = 1,
                                                DisplayText = "Algemeen",
                                                Value = "Algemeen"
                                            }
                                    }
                            }
                    };
            }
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
                return new List<SourceItem>
                    {
                        new SourceItem
                            {
                                DisplayCode = "Accountantspraktijk",
                                AllowSearch = true,
                                Title = "Accountantspraktijk",
                                PublisherName = "SDU (NDFR)",
                                FormattedIssueNumber = "2007/08",
                                FormattedPublicationDate = "01-12-2007",
                            },
                        new SourceItem
                            {
                                DisplayCode = "AM",
                                AllowSearch = true,
                                Title = "Actualiteiten Mededingingsrecht",
                                PublisherName = "SDU",
                                FormattedIssueNumber = "2007/09",
                                FormattedPublicationDate = "01-11-2007",
                            }

                    };
            }
        }

        /// <summary>
        /// Gets the library catalog source list response data.
        /// </summary>
        /// <value>
        /// The library catalog source list response data.
        /// </value>
        private static SourceListResponse LibraryCatalogSourceListResponseData
        {
            get
            {
                var sourceListResponse = new SourceListResponse
                {
                    Count = 5
                };
                sourceListResponse.Sources.AddRange(LibraryCatalogSourceItems());
                return sourceListResponse;
            }
        }

        /// <summary>
        /// Gets the library catalog source items.
        /// </summary>
        /// <value>
        /// The library catalog source items.
        /// </value>
        private static List<SourceItem> LibraryCatalogSourceItems()
        {
            var sources = new List<SourceItem>();
            var sourceItem = new SourceItem
            {
                DisplayCode = "1424878",
                Title = "Practical projects in legal KM; A year of living knowledgeably - Druk:1 - 2016 - LI Catalogus Legal Intelligence",
                PublisherName = "Diversen"
            };
            sourceItem.SourceTypes.Add("Intern");
            sources.Add(sourceItem);
            sourceItem = new SourceItem
            {
                DisplayCode = "1424879",
                Title = "Companies and other legal persons under Netherlands law and Netherlands Antilles law; Volume 1 - Druk:onbekend - 2015 - LI Catalogus Legal Intelligence",
                PublisherName = "Kluwer"
            };
            sourceItem.SourceTypes.Add("Intern");
            sources.Add(sourceItem);
            sourceItem = new SourceItem
            {
                DisplayCode = "1424881",
                Title = "Infotrading Auteurs-, Media- en Informatierecht [AMI], tijdschrift voor - Druk:onbekend - 2015 - LI Catalogus Legal Intelligence",
                PublisherName = "Kluwer"
            };
            sourceItem.SourceTypes.Add("Intern");
            sources.Add(sourceItem);
            sourceItem = new SourceItem
            {
                DisplayCode = "2148580",
                Title = "Verbintenissen uit andere bron dan onrechtmatige daad of overeenkomst - Druk:1 - LI Catalogus Legal Intelligence",
                PublisherName = "Kluwer"
            };
            sourceItem.SourceTypes.Add("Intern");
            sources.Add(sourceItem);
            sourceItem = new SourceItem
            {
                DisplayCode = "LI Catalogus",
                Title = "(LI Catalogus)",
                PublisherName = "Diversen"
            };
            sourceItem.SourceTypes.Add("Intern");
            sources.Add(sourceItem);
            return sources;
        }

        /// <summary>
        /// Gets the series navigation group.
        /// </summary>
        /// <value>
        /// The series navigation group.
        /// </value>
        public static NavigationGroup SeriesNavigationGroup => new NavigationGroup
        {
            Field = SearchIndex.Series,
            NavigationItems = new List<NavigationItem>
            {
                new NavigationItem
                {
                    Count = 1,
                    DisplayText = "Arbeidswetgeving",
                    Value = "Series:100_Arbeidswetgeving"
                },
                new NavigationItem
                {
                    Count = 6,
                    DisplayText = "Boom Basics",
                    Value = "Series:100_Boom Basics"
                },
                new NavigationItem
                {
                    Count = 2,
                    DisplayText = "Fed Fiscale Brochures",
                    Value = "Series:100_Fed Fiscale Brochures"
                },
                new NavigationItem
                {
                    Count = 5,
                    DisplayText = "Fed fiscale studieserie",
                    Value = "Series:100_Fed fiscale studieserie"
                },
                new NavigationItem
                {
                    Count = 3,
                    DisplayText = "Monografieën BW (Serie)",
                    Value = "Series:100_Monografieën BW (Serie)"
                }
            }
        };

        #endregion
    }
}
