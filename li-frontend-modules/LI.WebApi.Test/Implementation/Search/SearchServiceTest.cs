using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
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
using System.Collections.ObjectModel;
using System.Linq;
using SearchRequest = LI.WebApi.Models.Version1.Search.SearchRequest;

namespace LI.WebApi.Test.Implementation.Search
{
    /// <summary>
    /// Search service test class
    /// </summary>
    [TestClass]
    public class SearchServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchService _target;

        /// <summary>
        /// The mock logging service proxy
        /// </summary>
        private Mock<ILoggingServiceProxy> _mockLoggingServiceProxy;

        /// <summary>
        /// The mock text search service
        /// </summary>
        private Mock<ITextSearchServiceProxy> _mockTextSearchService;

        /// <summary>
        /// The mock special feature search service
        /// </summary>
        private Mock<ISpecialFeatureSearchServiceProxy> _mockSpecialFeatureSearchService;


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
            _mockLoggingServiceProxy = new Mock<ILoggingServiceProxy>();
            _mockLoggingServiceProxy.SetupAllProperties();
            _mockTextSearchService = new Mock<ITextSearchServiceProxy>();
            _mockTextSearchService.SetupAllProperties();
            _mockSpecialFeatureSearchService = new Mock<ISpecialFeatureSearchServiceProxy>();
            _mockSpecialFeatureSearchService.SetupAllProperties();

            var controller = new SearchV1Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "search", new Uri("https://localhost/LIWebApi/search"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            apiControllerMockup.Set();
            _target = new SearchService(_mockLoggingServiceProxy.Object, _mockTextSearchService.Object, _mockSpecialFeatureSearchService.Object) { Controller = controller };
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
        /// Scenario: Test "ExecuteSearch"  method with basic search
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchV2Test()
        {
            //Arrange
            var request = new SearchRequest
            {
                Q = "recht",
                Fq = new List<string>
                        {
                            "PublicationYearGroup:2010-heden"
                        }
            };
            Model.BusinessModel.SearchV2.SearchRequest expectedRequestData = null;
            _mockTextSearchService.Setup(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>())).Returns(GetSearchResponse()).Callback((Model.BusinessModel.SearchV2.SearchRequest requestData) => { expectedRequestData = requestData; });
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ExecuteSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(expectedRequestData);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("https://localhost/LIWeb/documents/11589816?app=API&docindex=1&stext=recht", actual.Documents.First().Url);
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(actual.Documents.First().UrlWithAutoLogOnToken));
            CollectionAssert.AreEqual(new[] { "18/4799", "ECLI:NL:CRVB:2020:260", "TAR/2020/000005", "TAR/2020/000051" }, actual.Documents.First().SearchNumbers.ToArray());
            Assert.AreEqual(5, actual.NavigationGroups.Count);
            Assert.AreEqual("Rechtspraak", actual.NavigationGroups.First().Navigations.First().Text);
            Assert.AreEqual(SearchType.Basic, expectedRequestData.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, expectedRequestData.Sort);
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.AtLeastOnce);
            _mockSpecialFeatureSearchService.Verify(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>()), Times.Never);
            _mockSpecialFeatureSearchService.Verify(x => x.GetSpecialFeatures(It.IsAny<SpecialFeatureOptionRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ExecuteSearchWithSpaceSearchText"  method with basic search in which search text having space
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithSpaceSearchTextV2Test()
        {
            //Arrange
            var request = new SearchRequest
            {
                Q = "belanghebbende afgeleid belang",
                Fq = new List<string>
                    {
                        "PublicationYearGroup:2010-heden"
                    }
            };
            Model.BusinessModel.SearchV2.SearchRequest expectedRequestData = null;
            _mockTextSearchService.Setup(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>())).Returns(GetSearchResponse()).Callback((Model.BusinessModel.SearchV2.SearchRequest requestData) => { expectedRequestData = requestData; });
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ExecuteSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(expectedRequestData);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("https://localhost/LIWeb/documents/11589816?app=API&docindex=1&stext=belanghebbende+afgeleid+belang", actual.Documents.First().Url);
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(actual.Documents.First().UrlWithAutoLogOnToken));
            CollectionAssert.AreEqual(new[] { "18/4799", "ECLI:NL:CRVB:2020:260", "TAR/2020/000005", "TAR/2020/000051" }, actual.Documents.First().SearchNumbers.ToArray());
            Assert.AreEqual(5, actual.NavigationGroups.Count);
            Assert.AreEqual("Rechtspraak", actual.NavigationGroups.First().Navigations.First().Text);
            Assert.AreEqual(SearchType.Basic, expectedRequestData.SearchType);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, expectedRequestData.Sort);
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.AtLeastOnce);
            _mockSpecialFeatureSearchService.Verify(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>()), Times.Never);
            _mockSpecialFeatureSearchService.Verify(x => x.GetSpecialFeatures(It.IsAny<SpecialFeatureOptionRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ExecuteSearch" method with special features
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithSpecialFeaturesTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                Q = "recht",
                Fq = new List<string>
                        {
                            "PublicationYearGroup:2010-heden"
                        },
                ShowSpecialFeature = true
            };
            Model.BusinessModel.SearchV2.SearchRequest expectedRequestData = null;
            _mockTextSearchService.Setup(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>())).Returns(GetSearchResponse()).Callback((Model.BusinessModel.SearchV2.SearchRequest requestData) => { expectedRequestData = requestData; });
            _mockSpecialFeatureSearchService.Setup(x => x.GetSpecialFeatures(It.IsAny<SpecialFeatureOptionRequest>())).Returns(GetSpecialFeatures());
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ExecuteSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(expectedRequestData);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            var firstDocument = actual.Documents.FirstOrDefault();
            Assert.IsNotNull(firstDocument);
            Assert.AreEqual("https://localhost/LIWeb/documents/11589816?app=API&docindex=1&stext=recht", firstDocument.Url);
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(firstDocument.UrlWithAutoLogOnToken));
            CollectionAssert.AreEqual(new[] { "18/4799", "ECLI:NL:CRVB:2020:260", "TAR/2020/000005", "TAR/2020/000051" }, firstDocument.SearchNumbers.ToArray());
            Assert.AreEqual(4, firstDocument.SpecialFeatures.Count);
            var lastDocument = actual.Documents.LastOrDefault();
            Assert.IsNotNull(lastDocument);
            Assert.IsNull(lastDocument.SpecialFeatures);
            Assert.AreEqual(5, actual.NavigationGroups.Count);
            Assert.AreEqual("Rechtspraak", actual.NavigationGroups.First().Navigations.First().Text);
            Assert.AreEqual(SearchType.Basic, expectedRequestData.SearchType);
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.AtLeastOnce);
            _mockTextSearchService.Verify(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>()), Times.Once);
            _mockSpecialFeatureSearchService.Verify(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ExecuteSearch" with cross reference search method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteCrossReferenceSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                Q = "recht",
                Fq = new List<string>
                        {
                            "PublicationYearGroup:2010-heden"
                        },
                ShowSpecialFeature = true,
                Sf = "LAW_HISTORY",
                DocumentId = "11589818"
            };
            Model.BusinessModel.SearchV2.SearchRequest expectedRequestData = null;
            _mockSpecialFeatureSearchService.Setup(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>())).Returns(GetSearchResponse()).Callback((Model.BusinessModel.SearchV2.SearchRequest requestData) => { expectedRequestData = requestData; });
            _mockSpecialFeatureSearchService.Setup(x => x.GetSpecialFeatures(It.IsAny<SpecialFeatureOptionRequest>())).Returns(GetSpecialFeatures());
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.ExecuteSearch(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(expectedRequestData);
            Assert.AreEqual(SearchType.ParliamentHistory, expectedRequestData.SearchType);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            var firstDocument = actual.Documents.FirstOrDefault();
            Assert.IsNotNull(firstDocument);
            Assert.AreEqual("https://localhost/LIWeb/documents/11589816?app=API&docindex=1&stext=recht", firstDocument.Url);
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(firstDocument.UrlWithAutoLogOnToken));
            CollectionAssert.AreEqual(new[] { "18/4799", "ECLI:NL:CRVB:2020:260", "TAR/2020/000005", "TAR/2020/000051" }, firstDocument.SearchNumbers.ToArray());
            Assert.AreEqual(4, firstDocument.SpecialFeatures.Count);
            var lastDocument = actual.Documents.LastOrDefault();
            Assert.IsNotNull(lastDocument);
            Assert.IsNull(lastDocument.SpecialFeatures);
            Assert.AreEqual(5, actual.NavigationGroups.Count);
            Assert.AreEqual("Rechtspraak", actual.NavigationGroups.First().Navigations.First().Text);
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.AtLeastOnce);
            _mockTextSearchService.Verify(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>()), Times.Never);
            _mockSpecialFeatureSearchService.Verify(x => x.Execute(It.IsAny<Model.BusinessModel.SearchV2.SearchRequest>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the search response.
        /// </summary>
        /// <returns></returns>
        private static SearchResponse GetSearchResponse()
        {
            var response = new SearchResponse
            {
                Count = 2
            };
            response.Documents.AddRange(new Collection<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document
                {
                    NumericDateAdded = 20150218,
                    DisplaySubtitle = "Tijdschriften - Onbekend - 18-02-2015",
                    DisplayTitle = "Test",
                    DocumentType = "Toezichthouders",
                    Id = "11589816",
                    IssuingInstitution = "ACM",
                    Jurisdiction = "Nederland",
                    LawArea = new List<string> {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                    NumericPublicationDate = 20150218,
                    ResultDocumentType = "DEFAULT",
                    Title = "Test",
                    Url = "documents/11589816"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    NumericDateAdded = 20120216,
                    DisplaySubtitle = "Nieuws - Onbekend - 15-02-2012",
                    DisplayTitle = "Commissariaat voor de Media - Test",
                    DocumentType = "Toezichthouders",
                    Id = "7792222",
                    IssuingInstitution = "Commissariaat voor de Media",
                    Jurisdiction = "Nederland",
                    LawArea = new List<string>(),
                    OriginalUrl = "http://www.cvdm.nl/content.jsp?objectid=12695",
                    NumericPublicationDate = 20120215,
                    ResultDocumentType = "DEFAULT",
                    Title = "Commissariaat voor de Media - Test",
                    Url = "documents/7792222"
                }
            });
            response.Documents.First().SearchNumbers.AddRange(new[] { "18/4799", "ECLI:NL:CRVB:2020:260", "TAR/2020/000005", "TAR/2020/000051" });
            response.NavigationGroups.AddRange(new Collection<NavigationGroup>
            {
                new NavigationGroup
                {

                    DisplayText = "Nederland",
                    Field = "Jurisdiction_HF",
                    NavigationItems = new Collection<NavigationItem>
                    {
                        new NavigationItem
                        {
                            Count = 2424,
                            DisplayText = "Rechtspraak",
                            Value = "1|010_Nederland|010_Rechtspraak"
                        }
                    }
                },
                new NavigationGroup
                {

                    Field = "Jurisdiction_HF",
                    NavigationItems = new Collection<NavigationItem>
                    {
                        new NavigationItem
                        {
                            Count = 151,
                            DisplayText = "Officiële publicaties",
                            Value = "1|011_Lokaal|030_Officiële publicaties"
                        }
                    }
                },
                new NavigationGroup
                {

                    Field = "Source_HF",
                    NavigationItems = new Collection<NavigationItem>
                    {
                        new NavigationItem
                        {
                            Count = 10,
                            DisplayText = "Officiële Tijdschriften",
                            Value = "0|200_Tijdschriften"
                        }
                    }
                },
                new NavigationGroup
                {

                    Field = "IssuingInstitution_HF",
                    NavigationItems = new Collection<NavigationItem>
                    {
                        new NavigationItem
                        {
                            Count = 10,
                            DisplayText = "Centrale Nederlandse rechtscolleges",
                            Value = "0|001_Centrale Nederlandse rechtscolleges"
                        }
                    }
                },
                new NavigationGroup
                {

                    Field = "PublicationDateYear",
                    NavigationItems = new Collection<NavigationItem>
                    {
                        new NavigationItem
                        {
                            Count = 10,
                            DisplayText = "2010",
                            Value = "2010"
                        }
                    }
                }
            });
            response.AlertDetail = new AlertDetail()
            {
                Name = "abc",
                SearchType = "basic search",
                AlertSent = DateTime.UtcNow
            };
            return response;
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <returns>Returns special feature links</returns>
        private static ICollection<DocumentSpecialFeature> GetSpecialFeatures()
        {
            var specialFeatures = new List<DocumentSpecialFeature>();
            var documentSpecialFeature = new DocumentSpecialFeature { DocumentId = "11589816" };
            documentSpecialFeature.SpecialFeatures.AddRange(new List<SpecialFeatureLink>
            {
                new SpecialFeatureLink{
                    Name = "LAW_HISTORY",
                    DisplayLabel = "Geschiedenis",
                    Url = null,
                    Action = "SEARCH",
                    Tooltip = "Parlementaire stukken"
                },
                new SpecialFeatureLink{
                    Name = "LAW_DELEGATED",
                    DisplayLabel = "Gedelegeerde regelgeving",
                    Url = null,
                    Action = "SEARCH",
                    Tooltip = "Regelgeving die op deze regeling is gebaseerd"
                },
                new SpecialFeatureLink{
                    Name = "LAW_REFERENCE",
                    DisplayLabel = "Verwijzingen naar deze regeling",
                    Url = null,
                    Action = "SEARCH",
                    Tooltip = "Verwijzingen vanuit andere regelgeving naar deze regeling"
                },
                new SpecialFeatureLink{
                    Name = "MENTIONS",
                    DisplayLabel = "Vermeldingen",
                    Url = null,
                    Action = "SEARCH",
                    Tooltip = "Vermeldingen in andere documenten naar dit document"
                }
            });
            specialFeatures.Add(documentSpecialFeature);
            var documentWithoutSpecialFeature = new DocumentSpecialFeature { DocumentId = "7792222" };
            specialFeatures.Add(documentWithoutSpecialFeature);
            return specialFeatures;
        }

        #endregion
    }
}
