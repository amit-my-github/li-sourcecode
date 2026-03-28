using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feature search helper test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureSearchHelperTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISpecialFeatureSearchHelper _target;

        /// <summary>
        /// The mock special feature search information provider
        /// </summary>
        private Mock<ISpecialFeatureSearchInformationProvider> _mockSpecialFeatureSearchInformationProvider;

        /// <summary>
        /// The mock special feature navigation provider
        /// </summary>
        private Mock<ISpecialFeatureNavigationProvider> _mockSpecialFeatureNavigationProvider;

        /// <summary>
        /// The mock navigation parser
        /// </summary>
        private Mock<INavigationParser> _mockNavigationParser;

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockSpecialFeatureSearchInformationProvider = new Mock<ISpecialFeatureSearchInformationProvider>();
            _mockSpecialFeatureNavigationProvider = new Mock<ISpecialFeatureNavigationProvider>();
            _mockNavigationParser = new Mock<INavigationParser>();
            _target = new SpecialFeatureSearchHelper(subSiteCode, _mockSpecialFeatureSearchInformationProvider.Object, _mockSpecialFeatureNavigationProvider.Object, _mockNavigationParser.Object)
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
        /// Scenario: Test "GetSpecialFeatureSearchData" method to set special feature related information.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetSpecialFeatureSearchDataTest()
        {
            //Arrange
            const int companyId = 729;
            _mockSpecialFeatureSearchInformationProvider.Setup(x => x.GetInformation()).Returns(GetSpecialFeatureSearchDataInformation());

            //Act
            var actual = _target.GetSpecialFeatureSearchData(SearchRequest, companyId, false);
            
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("10001", actual.DocumentId);
            Assert.AreEqual("Document Title", actual.DocumentTitle);
            Assert.AreEqual("documents/10001?srcfrm=PHResults", actual.DocumentUrl);
            Assert.IsFalse(actual.IsLaw);
            Assert.IsNotNull(actual.CurrentSpecialFeatureLink);
            Assert.AreEqual(SpecialFeatureLinkType.LawHistory, actual.CurrentSpecialFeatureLink.Name);
            Assert.AreEqual(2, actual.SpecialFeatureLinks.Count);
            Assert.AreEqual(SpecialFeatureLinkType.Ecli, actual.SpecialFeatureLinks.Last().Name);
            Assert.IsTrue(actual.ShowLawLink);
            Assert.AreEqual("20001", actual.DocumentIdOfLaw);
            Assert.IsTrue(actual.ShowParliamentSummaryLink);
            Assert.AreEqual("Overzicht", actual.ParliamentSummaryLinkLabel);
            Assert.AreEqual(SpecialFeatureLinkType.What, actual.ParliamentSummarySpecialFeatureName);
            Assert.IsNotNull(actual.Query);
            var actualLawHistoryQuery = actual.Query as SolrQuery;
            Assert.IsNotNull(actualLawHistoryQuery);
            Assert.AreEqual("{!simple qf=SearchNumbers v=\"STB/1881/000035 STB/1886/000064\"}", actualLawHistoryQuery.Query);
        }
        
        /// <summary>
        /// Scenario: Test " SetNavigation" method based on special feature related information.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SetNavigationTest()
        {
            //Arrange
            var searchResponse = SearchResponse();
            searchResponse.Count = 1;
            var request = SearchRequest;
            request.SearchOption = new SearchOption { PreventNavigation = false };
            _mockSpecialFeatureNavigationProvider.Setup(x => x.GetNavigation(It.IsAny<List<NavigationGroup>>())).Returns(NavigationGroupsWithSpecialFeatures());

            //Act
            var actual = _target.GetNavigation(GetSpecialFeatureSearchDataInformation(), searchResponse.NavigationGroups);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.HasItem());
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(CustomNavigations.DocumentLink, actual.First().Field);
            Assert.AreEqual(2, actual.First().NavigationItems.Count);
            _mockSpecialFeatureNavigationProvider.Verify(x => x.GetNavigation(It.IsAny<List<NavigationGroup>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test " SetNavigation" method based on special feature related information.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ParseNavigationTest()
        {
            //Arrange
            _mockNavigationParser.SetupGet(x => x.GroupSortingPriority).Returns(new Dictionary<string, int>());
            var navigationGroups = NavigationGroupsWithSpecialFeatures();
            navigationGroups.Add(FacetFieldNavigationGroup);
            var parseResult = new NavigationParseResult();
            parseResult.NavigationGroups.AddRange(navigationGroups);
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<int>())).Returns(parseResult);

            //Act
            var actual = _target.ParseNavigation(ResultTestData, 114907);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NavigationGroups.HasItem());
            Assert.AreEqual(3, actual.NavigationGroups.Count);
            Assert.AreEqual(CustomNavigations.DocumentLink, actual.NavigationGroups.First().Field);
            Assert.AreEqual(2, actual.NavigationGroups.First().NavigationItems.Count);
            Assert.AreEqual(SearchIndex.SourceHf, actual.NavigationGroups.Last().Field);
            Assert.AreEqual(4, actual.NavigationGroups.Last().NavigationItems.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the request.
        /// </summary>
        /// <returns>Returns search request.</returns>
        private static SearchRequest SearchRequest => new SearchRequest
        {
            SpecialFeatureSearch = new SpecialFeatureSearch { DocumentId = "10001", SpecialFeatureName = SpecialFeatureLinkType.LawHistory },
            UserId = 114907
        };

        /// <summary>
        /// Searches the response.
        /// </summary>
        /// <returns>Returns search response.</returns>
        private static SearchResponse SearchResponse()
        {
            var searchResponse = new SearchResponse();
            searchResponse.NavigationGroups.Add(NavigationGroup);
            return searchResponse;
        }

        /// <summary>
        /// Gets the law navigator result test data.
        /// </summary>
        /// <value>
        /// The law navigator result test data.
        /// </value>
        private static SolrResult ResultTestData
        {
            get
            {
                var result = new SolrResult
                {
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                              new DocumentField(SearchIndex.Id, "22075627"),
                              new DocumentField(SearchIndex.SpecialFeatures, new [] {"LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"STCRT/2019/005620\"}",
                                              "LAW_NAVIGATOR|link=https://navigator.nl/bwb/BWBR0041875?artikel=C36625231",
                                              "LAW_REFERENCE|SearchNumbers",
                                              "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0041875/C36625231",
                                              "TREATY|link=http://verdragenbank.overheid.nl/verdragen/010974"
                                }),
                              new DocumentField(SearchIndex.SearchNumbers, new [] {"BWBR0041875/C36625231", "BWBR0041875/C36625232"})
                            }
                        }
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                            {
                                {
                                    SearchIndex.SourceHf, new List<KeyValuePair<string, int>>
                                        {
                                            new KeyValuePair<string, int>("Overheidspublicaties", 1),
                                            new KeyValuePair<string, int>("Websites", 2),
                                            new KeyValuePair<string, int>("Naslagwerken", 3),
                                            new KeyValuePair<string, int>("Tijdschriften", 1)
                                        }
                                }
                            }
                };
                return result;
            }
        }

        /// <summary>
        /// Navigations the groups with special features.
        /// </summary>
        /// <returns>returns navigation group with special features.</returns>
        private static ICollection<NavigationGroup> NavigationGroupsWithSpecialFeatures()
        {
            var navigationGroups = new List<NavigationGroup>();
            var specialFeatureNavigation = new NavigationGroup
            {
                Field = CustomNavigations.DocumentLink,
                DisplayText = "Verwijzingen",
                SortingPriority = GroupSortingPriority.GetSortingPriority(CustomNavigations.DocumentLink),
                NavigationItems = new List<NavigationItem>()
            };
            specialFeatureNavigation.NavigationItems.Add(new NavigationItem
            {
                DisplayText = SpecialFeatureLinkType.LawHistory,
                Value = "Geschiedenis"
            });
            specialFeatureNavigation.NavigationItems.Add(new NavigationItem
            {
                DisplayText = SpecialFeatureLinkType.Ecli,
                Value = "Ecli"
            });
            navigationGroups.Add(specialFeatureNavigation);
            navigationGroups.Add(NavigationGroup);
            return navigationGroups;
        }

        /// <summary>
        /// Gets the facet field navigation group.
        /// </summary>
        /// <returns>Returns facet field navigation group.</returns>
        private static NavigationGroup FacetFieldNavigationGroup => new NavigationGroup
        {
            Field = SearchIndex.SourceHf,
            DisplayText = null,
            SortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.SourceHf),
            NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem {DisplayText = "Overheidspublicaties", Value = "0|450_Overheidspublicaties", SortingPriority = 1, Count = 12},
                    new NavigationItem {DisplayText = "Websites", Value = "0|800_Websites", SortingPriority = 2, Count = 4},
                    new NavigationItem {DisplayText = "Naslagwerken", Value = "0|500_Naslagwerken", SortingPriority = 3, Count = 3},
                    new NavigationItem {DisplayText = "Tijdschriften", Value = "0|200_Tijdschriften", SortingPriority = 4, Count = 1}
                }
        };

        /// <summary>
        /// Gets the navigation groups.
        /// </summary>
        /// <returns>Returns navigation groups.</returns>
        private static NavigationGroup NavigationGroup => new NavigationGroup
        {
            Field = SearchIndex.JurisdictionHf,
            DisplayText = "Nederland",
            SortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.JurisdictionHf),
            NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem { DisplayText = "Wet- en regelgeving", Value = "1|010_Nederland|020_Wet- en regelgeving", SortingPriority = 1, Count = 1 },
                    new NavigationItem { DisplayText = "Officiële publicaties", Value = "1|010_Nederland|030_Officiële publicaties", SortingPriority = 2, Count = 127 }
                }
        };

        /// <summary>
        /// Gets the special feature search data information.
        /// </summary>
        /// <returns>Returns special feature search data.</returns>
        private static SpecialFeatureSearchData GetSpecialFeatureSearchDataInformation()
        {
            var specialFeatureSearchData = new SpecialFeatureSearchData
            {
                DocumentId = "10001",
                DocumentTitle = "Document Title",
                DocumentUrl = "documents/10001?srcfrm=PHResults",
                IsLaw = false,
                CurrentSpecialFeatureLink = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands),
                ShowLawLink = true,
                DocumentIdOfLaw = "20001",
                SpecialFeatureNameOfLaw = SpecialFeatureLinkType.LawHistory,
                ShowParliamentSummaryLink = true,
                ParliamentSummaryLinkLabel = "Overzicht",
                ParliamentSummarySpecialFeatureName = SpecialFeatureLinkType.What
            };
            specialFeatureSearchData.SpecialFeatureLinks.AddRange(new List<SpecialFeatureLink>
            {
                SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands),
                SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands)
            });
            specialFeatureSearchData.Query = new SolrQuery("{!simple qf=SearchNumbers v=\"STB/1881/000035 STB/1886/000064\"}");
            return specialFeatureSearchData;
        }

        #endregion
    }
}
