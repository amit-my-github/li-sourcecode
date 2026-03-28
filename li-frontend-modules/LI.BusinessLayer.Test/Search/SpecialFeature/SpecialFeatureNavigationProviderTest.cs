using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.Navigation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feature navigation provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureNavigationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISpecialFeatureNavigationProvider _target;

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
            _target = new SpecialFeatureNavigationProvider(subSiteCode)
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
        /// Scenario: Test "Reset" method.
        /// Expectation: Result should be match with expectation. 
        ///</summary>
        [TestMethod]
        public void ResetTest()
        {
            //Arrange
            _target.PreventNavigation = true;
            _target.SpecialFeatureSearchData = new SpecialFeatureSearchData();

            //Act
            _target.Reset();

            //Assert
            Assert.IsNull(_target.SpecialFeatureSearchData);
            Assert.IsFalse(_target.PreventNavigation);
        }

        /// <summary>
        /// Scenario: Test "GetNavigation" method without special feature search data.
        /// Expectation: Result should be match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetNavigationWithoutSpecialFeatureSearchDataTest()
        {
            //Arrange
            _target.Reset();

            //Act
            var actualNavigationGroups = _target.GetNavigation(NavigationGroups);

            //Assert
            Assert.IsNotNull(actualNavigationGroups);
            Assert.AreEqual(2, actualNavigationGroups.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, actualNavigationGroups.First().Field);
        }

        /// <summary>
        /// Scenario: Test "GetNavigation" method with prevent special feature navigation.
        /// Expectation: Result should be match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetNavigationWithPreventSpecialFeatureNavigationTest()
        {
            //Arrange
            _target.Reset();
            _target.PreventNavigation = true;
            _target.SpecialFeatureSearchData = new SpecialFeatureSearchData();
            _target.SpecialFeatureSearchData.SpecialFeatureLinks.AddRange(SpecialFeatures);

            //Act
            var actualNavigationGroups = _target.GetNavigation(NavigationGroups);

            //Assert
            Assert.IsNotNull(actualNavigationGroups);
            Assert.AreEqual(2, actualNavigationGroups.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, actualNavigationGroups.First().Field);
        }

        /// <summary>
        /// Scenario: Test "GetNavigation" method when user had click on special feature link whose action is search and is not law history of document.
        /// Expectation: Result should be match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetNavigationWhenUserClickOnOtherSearchableSpecialFeatureLinkTest()
        {
            //Arrange
            _target.Reset();
            _target.SpecialFeatureSearchData = new SpecialFeatureSearchData { CurrentSpecialFeatureLink = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawReference, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands), DocumentId = "10001" };
            _target.SpecialFeatureSearchData.SpecialFeatureLinks.AddRange(SpecialFeatures);

            //Act
            var actualNavigationGroups = _target.GetNavigation(NavigationGroups);

            //Assert
            Assert.IsNotNull(actualNavigationGroups);
            Assert.AreEqual(2, actualNavigationGroups.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, actualNavigationGroups.First().Field);
        }

        /// <summary>
        /// Scenario: Test "GetNavigation" method when user had click on law history special feature link of document.
        /// Expectation: Result should be match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetNavigationWhenUserClickOnLawHistorySpecialFeatureLinkTest()
        {
            //Arrange
            var navigationGroups = NavigationGroups;
            navigationGroups.Add(ParliamentDossierNumbersGroup);
            _target.Reset();
            _target.SpecialFeatureSearchData = new SpecialFeatureSearchData { CurrentSpecialFeatureLink = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands), ShowParliamentDossierNumberNavigation = true, DocumentId = "10001" };
            _target.SpecialFeatureSearchData.SpecialFeatureLinks.AddRange(SpecialFeatures);

            //Act
            var actualNavigationGroups = _target.GetNavigation(navigationGroups);

            //Assert
            Assert.IsNotNull(actualNavigationGroups);
            Assert.AreEqual(3, actualNavigationGroups.Count);
            Assert.AreEqual(SearchIndex.ParlDossierNumber, actualNavigationGroups.First().Field);
            Assert.IsTrue(actualNavigationGroups.First().NavigationItems.HasItem());
            Assert.AreEqual(5, actualNavigationGroups.First().NavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test "GetNavigation" method when document has special feature than not require to show it inside filter panel.
        /// Expectation: Result should be match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetNavigationWhenDocumentHasSpecialFeatureForDocumentTest()
        {
            //Arrange
            _target.Reset();
            _target.SpecialFeatureSearchData = new SpecialFeatureSearchData();
            _target.SpecialFeatureSearchData.SpecialFeatureLinks.Add(SpecialFeatures.First());

            //Act
            var actualNavigationGroups = _target.GetNavigation(NavigationGroups);

            //Assert
            Assert.IsNotNull(actualNavigationGroups);
            Assert.AreEqual(2, actualNavigationGroups.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, actualNavigationGroups.First().Field);
        }

        /// <summary>
        /// Scenario: Test "GetNavigation" method when document has special features of document than require to show it inside filter panel.
        /// Expectation: Result should be match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetNavigationWhenDocumentHasSpecialFeaturesForDocumentTest()
        {
            //Arrange
            _target.Reset();
            _target.SpecialFeatureSearchData = new SpecialFeatureSearchData();
            _target.SpecialFeatureSearchData.SpecialFeatureLinks.AddRange(SpecialFeatures);

            //Act
            var actualNavigationGroups = _target.GetNavigation(NavigationGroups);

            //Assert
            Assert.IsNotNull(actualNavigationGroups);
            Assert.AreEqual(3, actualNavigationGroups.Count);
            Assert.AreEqual(CustomNavigations.DocumentLink, actualNavigationGroups.First().Field);
            Assert.AreEqual(3, actualNavigationGroups.First().NavigationItems.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, actualNavigationGroups.ElementAt(1).Field);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <value>
        /// The special features.
        /// </value>
        public static ICollection<SpecialFeatureLink> SpecialFeatures => new List<SpecialFeatureLink>
        {
            SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.Filter, CultureCode.DutchNetherlands),
            SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawReference, DocumentLinkDisplayType.Filter, CultureCode.DutchNetherlands),
            SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawDelegated, DocumentLinkDisplayType.Filter, CultureCode.DutchNetherlands)
        };

        /// <summary>
        /// Gets the navigation groups.
        /// </summary>
        /// <returns></returns>
        public static ICollection<NavigationGroup> NavigationGroups => new List<NavigationGroup>
        {
            new NavigationGroup
            {
                Field = SearchIndex.SourceHf,
                DisplayText = null,
                SortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.SourceHf),
                NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem { DisplayText = "Overheidspublicaties", Value = "0|450_Overheidspublicaties", SortingPriority = 1, Count = 128 },
                    new NavigationItem { DisplayText = "Naslagwerken", Value = "0|500_Naslagwerken", SortingPriority = 2, Count = 127 },
                    new NavigationItem { DisplayText = "Boeken", Value = "0|550_Boeken", SortingPriority = 3, Count = 127 }
                }
            },
            new NavigationGroup
            {
                Field = SearchIndex.JurisdictionHf,
                DisplayText = "Nederland",
                SortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.JurisdictionHf),
                NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem { DisplayText = "Wet- en regelgeving", Value = "1|010_Nederland|020_Wet- en regelgeving", SortingPriority = 1, Count = 1 },
                    new NavigationItem { DisplayText = "Officiële publicaties", Value = "1|010_Nederland|030_Officiële publicaties", SortingPriority = 2, Count = 127 }
                }
            }
        };

        /// <summary>
        /// Gets the parliament dossier numbers group.
        /// </summary>
        /// <value>
        /// The parliament dossier numbers group.
        /// </value>
        public static NavigationGroup ParliamentDossierNumbersGroup => new NavigationGroup
        {
            Field = SearchIndex.ParlDossierNumber,
            DisplayText = null,
            SortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.ParlDossierNumber),
            NavigationItems = new List<NavigationItem>
            {
                new NavigationItem {DisplayText = "13209", Value = "13209", SortingPriority = 0, Count = 1},
                new NavigationItem {DisplayText = "19131", Value = "19131", SortingPriority = 0, Count = 1},
                new NavigationItem {DisplayText = "22531", Value = "22531", SortingPriority = 0, Count = 1},
                new NavigationItem {DisplayText = "33846", Value = "33846", SortingPriority = 0, Count = 6},
                new NavigationItem {DisplayText = "34887", Value = "34887", SortingPriority = 0, Count = 2}
            }
        };

        #endregion
    }
}
