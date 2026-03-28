using LI.BusinessLayer.Search.Profile;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.SearchV2.Profile;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Profile
{
    /// <summary>
    /// Profile provider test class
    /// </summary>
    [TestClass]
    public class ProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IProvider _target;

        /// <summary>
        /// The mock profile parser
        /// </summary>
        private Mock<IParser> _mockProfileParser;

        /// <summary>
        /// The mock profile searcher
        /// </summary>
        private Mock<ISearcher> _mockProfileSearcher;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockProfileParser = new Mock<IParser>();
            _mockProfileSearcher = new Mock<ISearcher>();
            _target = new Provider(SubSiteCode.LegalIntelligence, _mockProfileSearcher.Object, _mockProfileParser.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test GetProfileData with null request
        /// Expectation: Actual output should be null
        /// </summary>
        [TestMethod]
        public void GetProfileDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetProfileData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetProfileData with null extended result
        /// Expectation: Actual output should be null
        /// </summary>
        [TestMethod]
        public void GetProfileDataWithNullExtendedResultTest()
        {
            //Arrange 
            var profileRequest = new ProfileRequest
            {
                SearchText = "recht"
            };
            _mockProfileSearcher.Setup(x => x.Search(It.IsAny<ProfileRequest>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetProfileData(profileRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetProfileData with extended result for excluded filter.
        /// Expectation: Actual output should be not null and should match with expected data.
        /// </summary>
        [TestMethod]
        public void GetProfileDataWithExtendedResultForExcludedFilterTest()
        {
            //Arrange 
            var profileRequest = new ProfileRequest
            {
                SearchText = "auteurswet recht onrechtmatige daad HR NJ",
            };
            profileRequest.ExcludedFilters.Add("Sources:NJ");
            var thesaurusTerm = new ThesaurusTerm { Term = "onrechtmatige daad" };
            var narrowTerms = new List<ThesaurusTerm>();
            var narrowTerm = new ThesaurusTerm
            {
                Term = "onrechtmatig handelen"
            };
            narrowTerm.Synonyms.AddRange(new List<string> { "schuldeisers onredelijk benadeeld", "onredelijk benadelen schuldeisers" });
            narrowTerms.Add(narrowTerm);
            narrowTerm = new ThesaurusTerm { Term = "onbehoorlijke concurrentie" };
            narrowTerms.Add(narrowTerm);
            thesaurusTerm.NarrowTerms.AddRange(narrowTerms);
            var profiledata = new ProfileData();
            profiledata.ThesaurusTerms.AddRange(new List<ThesaurusTerm> { thesaurusTerm });
            profiledata.OtherTerms.AddRange(new List<Term> { new Term { Value = "recht" } });
            var references = new List<ThesaurusTerm>();
            var reference = new ThesaurusTerm
            {
                Term = "Burgerlijk Wetboek Boek 6 - Artikel 162"
            };
            reference.Synonyms.AddRange(new List<string> { "1401 BW oud", "1401 OBW" });
            references.Add(reference);
            reference = new ThesaurusTerm { Term = "Burgerlijk Wetboek Boek 6 - Artikel 163" };
            references.Add(reference);
            profiledata.References.AddRange(references);
            profiledata.PowerFilters.AddRange(new List<string> { "Hoge Raad", "NJ" });
            _mockProfileSearcher.Setup(x => x.Search(It.IsAny<ProfileRequest>())).Returns(new SolrResult { ExtendedResult = new ExtendedResult() });
            _mockProfileParser.Setup(x => x.Parse(It.IsAny<ExtendedResult>())).Returns(profiledata);

            //Act
            var actual = _target.GetProfileData(profileRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.AutoFilters);
            Assert.AreEqual(0, actual.AutoFilters.Count);
            Assert.IsNotNull(actual.PowerFilters);
            Assert.AreEqual(2, actual.PowerFilters.Count);
            Assert.AreEqual("Hoge Raad", actual.PowerFilters.ElementAt(0));
            Assert.IsNotNull(actual.References);
            Assert.AreEqual(2, actual.References.Count);
            Assert.AreEqual("Burgerlijk Wetboek Boek 6 - Artikel 162", actual.References.ElementAt(0).Term);
            Assert.IsNotNull(actual.References.ElementAt(0).Synonyms);
            Assert.AreEqual(2, actual.References.ElementAt(0).Synonyms.Count);
            Assert.AreEqual("1401 BW oud", actual.References.ElementAt(0).Synonyms.ElementAt(0));
            Assert.AreEqual("1401 OBW", actual.References.ElementAt(0).Synonyms.ElementAt(1));
            Assert.AreEqual("Burgerlijk Wetboek Boek 6 - Artikel 163", actual.References.ElementAt(1).Term);
            Assert.IsNotNull(actual.References.ElementAt(1).Synonyms);
            Assert.AreEqual(0, actual.References.ElementAt(1).Synonyms.Count);
            Assert.IsNotNull(actual.OtherTerms);
            Assert.AreEqual(1, actual.OtherTerms.Count);
            Assert.AreEqual("recht", actual.OtherTerms.ElementAt(0).Value);
            Assert.IsNotNull(actual.ThesaurusTerms);
            Assert.AreEqual(1, actual.ThesaurusTerms.Count);
            Assert.AreEqual("onrechtmatige daad", actual.ThesaurusTerms.ElementAt(0).Term);
            Assert.IsNotNull(actual.ThesaurusTerms.ElementAt(0).NarrowTerms);
            Assert.AreEqual(2, actual.ThesaurusTerms.ElementAt(0).NarrowTerms.Count);
            Assert.AreEqual("onrechtmatig handelen", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Term);
            Assert.IsNotNull(actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms);
            Assert.AreEqual(2, actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms.Count);
            Assert.AreEqual("schuldeisers onredelijk benadeeld", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms.ElementAt(0));
            Assert.AreEqual("onredelijk benadelen schuldeisers", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms.ElementAt(1));
            Assert.AreEqual("onbehoorlijke concurrentie", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Term);
            Assert.IsNotNull(actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Synonyms);
            Assert.AreEqual(0, actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Synonyms.Count);
        }

        /// <summary>
        /// Scenario: Test GetProfileData with extended result with auto-filter.
        /// Expectation: Actual output should be not null and should match with expected data.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.SearchV2.Profile.AutoFilterInformation.set_Text(System.String)")]
        [TestMethod]
        public void GetProfileDataWithExtendedResultForAutoFilterTest()
        {
            //Arrange 
            var profileRequest = new ProfileRequest
            {
                SearchText = "auteurswet recht onrechtmatige daad HR NJ",
            };

            var thesaurusTerm = new ThesaurusTerm { Term = "onrechtmatige daad" };
            var narrowTerms = new List<ThesaurusTerm>();
            var narrowTerm = new ThesaurusTerm
            {
                Term = "onrechtmatig handelen"
            };
            narrowTerm.Synonyms.AddRange(new List<string> { "schuldeisers onredelijk benadeeld", "onredelijk benadelen schuldeisers" });
            narrowTerms.Add(narrowTerm);
            narrowTerm = new ThesaurusTerm { Term = "onbehoorlijke concurrentie" };
            narrowTerms.Add(narrowTerm);
            thesaurusTerm.NarrowTerms.AddRange(narrowTerms);
            var profiledata = new ProfileData();
            profiledata.AutoFilters.AddRange(new List<AutoFilterInformation> { new AutoFilterInformation { Text = "NJ" } });
            profiledata.ThesaurusTerms.AddRange(new List<ThesaurusTerm> { thesaurusTerm });
            profiledata.OtherTerms.AddRange(new List<Term> { new Term { Value = "recht" } });
            var references = new List<ThesaurusTerm>();
            var reference = new ThesaurusTerm
            {
                Term = "Burgerlijk Wetboek Boek 6 - Artikel 162"
            };
            reference.Synonyms.AddRange(new List<string> { "1401 BW oud", "1401 OBW" });
            references.Add(reference);
            reference = new ThesaurusTerm { Term = "Burgerlijk Wetboek Boek 6 - Artikel 163" };
            references.Add(reference);
            profiledata.References.AddRange(references);
            profiledata.PowerFilters.AddRange(new List<string> { "Hoge Raad", "NJ" });

            _mockProfileSearcher.Setup(x => x.Search(It.IsAny<ProfileRequest>())).Returns(new SolrResult { ExtendedResult = new ExtendedResult() });
            _mockProfileParser.Setup(x => x.Parse(It.IsAny<ExtendedResult>())).Returns(profiledata);

            //Act
            var actual = _target.GetProfileData(profileRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.PowerFilters);
            Assert.AreEqual(2, actual.PowerFilters.Count);
            Assert.AreEqual("Hoge Raad", actual.PowerFilters.ElementAt(0));
            Assert.IsNotNull(actual.AutoFilters);
            Assert.AreEqual(1, actual.AutoFilters.Count);
            Assert.AreEqual("NJ", actual.AutoFilters.ElementAt(0).Text);
            Assert.IsNotNull(actual.References);
            Assert.AreEqual(2, actual.References.Count);
            Assert.AreEqual("Burgerlijk Wetboek Boek 6 - Artikel 162", actual.References.ElementAt(0).Term);
            Assert.IsNotNull(actual.References.ElementAt(0).Synonyms);
            Assert.AreEqual(2, actual.References.ElementAt(0).Synonyms.Count);
            Assert.AreEqual("1401 BW oud", actual.References.ElementAt(0).Synonyms.ElementAt(0));
            Assert.AreEqual("1401 OBW", actual.References.ElementAt(0).Synonyms.ElementAt(1));
            Assert.AreEqual("Burgerlijk Wetboek Boek 6 - Artikel 163", actual.References.ElementAt(1).Term);
            Assert.IsNotNull(actual.References.ElementAt(1).Synonyms);
            Assert.AreEqual(0, actual.References.ElementAt(1).Synonyms.Count);
            Assert.IsNotNull(actual.OtherTerms);
            Assert.AreEqual(1, actual.OtherTerms.Count);
            Assert.AreEqual("recht", actual.OtherTerms.ElementAt(0).Value);
            Assert.IsNotNull(actual.ThesaurusTerms);
            Assert.AreEqual(1, actual.ThesaurusTerms.Count);
            Assert.AreEqual("onrechtmatige daad", actual.ThesaurusTerms.ElementAt(0).Term);
            Assert.IsNotNull(actual.ThesaurusTerms.ElementAt(0).NarrowTerms);
            Assert.AreEqual(2, actual.ThesaurusTerms.ElementAt(0).NarrowTerms.Count);
            Assert.AreEqual("onrechtmatig handelen", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Term);
            Assert.IsNotNull(actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms);
            Assert.AreEqual(2, actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms.Count);
            Assert.AreEqual("schuldeisers onredelijk benadeeld", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms.ElementAt(0));
            Assert.AreEqual("onredelijk benadelen schuldeisers", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms.ElementAt(1));
            Assert.AreEqual("onbehoorlijke concurrentie", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Term);
            Assert.IsNotNull(actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Synonyms);
            Assert.AreEqual(0, actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Synonyms.Count);
        }

        /// <summary>
        /// Scenario: Test GetAutoFilters with null
        /// Expectation: Output should be empty list
        /// </summary>
        [TestMethod]
        public void GetAutoFiltersWithNullTest()
        {
            //Act
            var actual = _target.GetAutoFilters(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetAutoFilters with null extended result
        /// Expectation: Output should be empty list
        /// </summary>
        [TestMethod]
        public void GetAutoFiltersWithNullExtendedResultTest()
        {
            //Arrange 
            var profileRequest = new ProfileRequest
            {
                SearchText = "recht"
            };
            _mockProfileSearcher.Setup(x => x.Search(It.IsAny<ProfileRequest>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetAutoFilters(profileRequest);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetAutoFilters
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetAutoFiltersTest()
        {
            //Arrange 
            var profileRequest = new ProfileRequest
            {
                SearchText = "nj 2010"
            };
            var result = new SolrResult {ExtendedResult = new ExtendedResult()};
            result.ExtendedResult.AutoFilters.Add(new AutoFilter {Filter = "Source:NJ", Value = "NJ", Id = "DocRef/1", Occur = "+"});
            result.ExtendedResult.AutoFilters.Add(new AutoFilter { Filter = "DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]", Value = "2010", Id = "M123", Occur = "+" });
            _mockProfileSearcher.Setup(x => x.Search(It.IsAny<ProfileRequest>())).Returns(result);

            //Act
            var actual = _target.GetAutoFilters(profileRequest);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Source:NJ", actual.ElementAt(0));
            Assert.AreEqual("DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]", actual.ElementAt(1));
        }

        #endregion
    }
}
