using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Auto complete provider test class
    /// </summary>
    [TestClass]
    public class AutoCompleteProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAutoCompleteProvider _target;

        /// <summary>
        /// The mock text search auto complete suggestions reader
        /// </summary>
        private Mock<ITextSearchAutoCompleteSuggestionsReader> _mockTextSearchAutoCompleteSuggestionsReader;

        /// <summary>
        /// The mock access code provider
        /// </summary>
        private Mock<IAccessCodeProvider> _mockAccessCodeProvider;

        /// <summary>
        /// The mock recent search repository
        /// </summary>
        private Mock<IRecentSearchRepository> _mockRecentSearchRepository;

        /// <summary>
        /// The mock excluded public source access provider
        /// </summary>
        private Mock<IExcludedPublicSourceAccessProvider> _mockExcludedPublicSourceAccessProvider;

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
            _mockTextSearchAutoCompleteSuggestionsReader = new Mock<ITextSearchAutoCompleteSuggestionsReader>();
            _mockAccessCodeProvider = new Mock<IAccessCodeProvider>();
            _mockRecentSearchRepository = new Mock<IRecentSearchRepository>();
            _mockExcludedPublicSourceAccessProvider = new Mock<IExcludedPublicSourceAccessProvider>();
            _target = new AutoCompleteProvider(subSiteCode, _mockTextSearchAutoCompleteSuggestionsReader.Object, _mockAccessCodeProvider.Object, new DefaultQuerySerializer(new DefaultFieldSerializer()), _mockRecentSearchRepository.Object, _mockExcludedPublicSourceAccessProvider.Object)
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
        /// Scenario: Test "GetTextSearchSuggestions" method with empty search text.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetTextSearchSuggestionsWithEmptySearchTextTest()
        {
            //Arrange
            var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
            {
                SearchText = string.Empty,
                UserId = 1,
                CompanyId = 1,
                IsSourceRequest = false
            };

            //Act
            var actual = _target.GetTextSearchSuggestions(autoCompleteSuggestionRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockTextSearchAutoCompleteSuggestionsReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetTextSearchSuggestions" method.
        /// Expectation: Result should returns text auto complete suggestions. 
        ///</summary>
        [TestMethod]
        public void GetTextSearchSuggestionsTest()
        {
            //Arrange
            var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
            {
                SearchText = "aw",
                UserId = 1,
                CompanyId = 1,
                IsSourceRequest = false
            };
            _mockTextSearchAutoCompleteSuggestionsReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>())).Returns(Common.TestResourceHelper.GetFileData("TextSearchAutoCompleteSuggestions.json"));
            _mockExcludedPublicSourceAccessProvider.Setup(x => x.GetExcludedPublicSourceByCompany(It.IsAny<int>())).Returns(ExcludedPublicSourceDetails);
            _mockAccessCodeProvider.Setup(x => x.GetFreeAccessCodes(It.IsAny<int>())).Returns(new List<string>{"_FREE_"});
            _mockAccessCodeProvider.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(new AccessCodeDetail{AccessCodes = new List<string> { "KLU_NJ_NW" } });
            _mockRecentSearchRepository.Setup(x => x.GetRecentSearchSuggestionsByUserId(autoCompleteSuggestionRequest.UserId, autoCompleteSuggestionRequest.SearchText, ConfigurationParameter.MaxRecentSearchesShownInAutoComplete)).Returns(new List<string> { "AW", "AWBZ", "BW" });
            
            //Act
            var actual = _target.GetTextSearchSuggestions(autoCompleteSuggestionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Count);
            Assert.IsNotNull(actual.ElementAt(0).AutoCompleteSuggestions);
            Assert.AreEqual(AutoCompleteCategory.Thesaurus, actual.ElementAt(0).Name);
            Assert.AreEqual(4, actual.ElementAt(0).AutoCompleteSuggestions.Count);            
            Assert.AreEqual("AUTOCOMPLETE_CATEGORY_000867749", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(0).Id);
            Assert.AreEqual("Letter of awareness", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("q=Letter+of+awareness", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(0).SearchBehavior);
            Assert.AreEqual("AUTOCOMPLETE_CATEGORY_001002961", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(1).Id);
            Assert.AreEqual("Directive contracts negiotiated away from business premises", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(1).Suggestion);
            Assert.AreEqual("q=Directive+contracts+negiotiated+away+from+business+premises", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(1).SearchBehavior);
            Assert.IsNotNull(actual.ElementAt(1).AutoCompleteSuggestions);
            Assert.AreEqual(3, actual.ElementAt(1).AutoCompleteSuggestions.Count);
            Assert.AreEqual(AutoCompleteCategory.RecentSearches, actual.ElementAt(1).Name);
            Assert.AreEqual("AW", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("q=AW", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(0).SearchBehavior);
            Assert.AreEqual("AWBZ", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(1).Suggestion);
            Assert.AreEqual("q=AWBZ", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(1).SearchBehavior);
            Assert.IsNotNull(actual.ElementAt(2).AutoCompleteSuggestions);
            Assert.AreEqual(3, actual.ElementAt(2).AutoCompleteSuggestions.Count);
            Assert.AreEqual(AutoCompleteCategory.SourceTitle, actual.ElementAt(2).Name);
            Assert.AreEqual("AUTOCOMPLETE_SOURCE_000006922", actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(0).Id);
            Assert.AreEqual("Awb", actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("q=&fq=Source:Awb", actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(0).SearchBehavior);
            Assert.AreEqual("source-151", actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(0).SourceId);
            Assert.AreEqual(SourceType.Digibieb, actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(0).SourceType);
            Assert.AreEqual("AUTOCOMPLETE_SOURCE_000006989", actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(1).Id);
            Assert.AreEqual("AWR", actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(1).Suggestion);
            Assert.AreEqual("q=&fq=Source:AWR", actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(1).SearchBehavior);
            Assert.AreEqual("9510905", actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(1).SourceId);            
            Assert.AreEqual(SourceType.Internal, actual.ElementAt(2).AutoCompleteSuggestions.ElementAt(1).SourceType);      
            Assert.IsTrue(!actual.ElementAt(2).AutoCompleteSuggestions.Any(x => string.IsNullOrWhiteSpace(x.SourceId)));
            Assert.IsTrue(!actual.ElementAt(2).AutoCompleteSuggestions.Any(x => string.IsNullOrWhiteSpace(x.SourceType)));
            Assert.AreEqual(1, actual.Count(x => x.AutoCompleteSuggestions.Count == 4 && string.Equals(AutoCompleteCategory.Thesaurus, x.Name, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(6, actual.Count(x => x.AutoCompleteSuggestions.Count == 3));
            Assert.IsTrue(actual.Sum(x => x.AutoCompleteSuggestions.Count) <= 24);
            Assert.IsNotNull(actual.ElementAt(5).AutoCompleteSuggestions);
            Assert.AreEqual(2, actual.ElementAt(5).AutoCompleteSuggestions.Count);
            Assert.AreEqual(AutoCompleteCategory.InView, actual.ElementAt(5).Name);
            Assert.AreEqual("INVIEW_007919455", actual.ElementAt(5).AutoCompleteSuggestions.ElementAt(0).Id);
            Assert.AreEqual("Toepasselijkheid Titel 5.2 Awb", actual.ElementAt(5).AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("https://legal.inview.nl/document/idddb7571b4cbfc7f54438eeb01a21df99?idp=LegalIntelligence", actual.ElementAt(5).AutoCompleteSuggestions.ElementAt(0).Url);
            Assert.AreEqual("q=Toepasselijkheid+Titel+5.2+Awb", actual.ElementAt(5).AutoCompleteSuggestions.ElementAt(0).SearchBehavior);
        }

        /// <summary>
        /// Scenario: Test "GetTextSearchSuggestions" method with null suggestions.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetTextSearchSuggestionsWithNullSuggestionsTest()
        {
            //Arrange
            var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
            {
                SearchText = "aw",
                UserId = 1,
                CompanyId = 1,
                IsSourceRequest = false
            };
            _mockTextSearchAutoCompleteSuggestionsReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>())).Returns(string.Empty);
            _mockAccessCodeProvider.Setup(x => x.GetFreeAccessCodes(It.IsAny<int>())).Returns(new List<string> { "_FREE_" });
            _mockAccessCodeProvider.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(new AccessCodeDetail { AccessCodes = new List<string> { "KLU_NJ_NW" } }); 
            _mockExcludedPublicSourceAccessProvider.Setup(x => x.GetExcludedPublicSourceByCompany(It.IsAny<int>())).Returns(ExcludedPublicSourceDetails);

            //Act
            var actual = _target.GetTextSearchSuggestions(autoCompleteSuggestionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockTextSearchAutoCompleteSuggestionsReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetAuthorSuggestions" method with empty search author.
        /// Expectation: Result should be empty. 
        ///</summary>
        [TestMethod]
        public void GetAuthorSuggestionsWithEmptySearchTextTest()
        {
            //Act
            var actual = _target.GetAuthorSuggestions(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAuthorSuggestions" method with empty suggestions.
        /// Expectation: Result should be empty. 
        ///</summary>
        [TestMethod]
        public void GetAuthorSuggestionsWithEmptySuggestionsTest()
        {
            //Arrange
            _mockTextSearchAutoCompleteSuggestionsReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>())).Returns(string.Empty);

            //Act
            var actual = _target.GetAuthorSuggestions("kl");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAuthorSuggestions" method.
        /// Expectation: Result should returns author auto complete suggestions. 
        ///</summary>
        [TestMethod]
        public void GetAuthorSuggestionsTest()
        {
            //Arrange
            _mockTextSearchAutoCompleteSuggestionsReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>())).Returns(Common.TestResourceHelper.GetFileData("AuthorSearchAutoCompleteSuggestions.json"));

            //Act
            var actual = _target.GetAuthorSuggestions("kl");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual("Klaassen, C.J.M.", actual.ElementAt(0));
            Assert.AreEqual("Klomp, R.J.Q.", actual.ElementAt(1));
            Assert.AreEqual("Kleijn, X.", actual.ElementAt(2));
            Assert.AreEqual("Kleijn, W.M.", actual.ElementAt(3));
            Assert.AreEqual("Kloosterhuis, H.T.M.", actual.ElementAt(4));
            Assert.AreEqual("Kloosterman, A.M.", actual.ElementAt(5));
            Assert.AreEqual("Kluiver de, H.J.", actual.ElementAt(6));
            Assert.AreEqual("Klinkert-Cino, J.A.M.", actual.ElementAt(7));
            Assert.AreEqual("Driessen-Kleijn, J.I.", actual.ElementAt(8));
            Assert.AreEqual("Kloostra, J.", actual.ElementAt(9));
        }

        /// <summary>
        /// Scenario: Test "GetTextSearchSuggestions" method to get source suggestions.
        /// Expectation: Result should returns source auto complete suggestions. 
        ///</summary>
        [TestMethod]
        public void GetSourceAutoCompleteSuggestionsTest()
        {
            //Arrange
            var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
            {
                SearchText = "br",
                UserId = 1,
                CompanyId = 1,
                IsSourceRequest = true
            };
            _mockTextSearchAutoCompleteSuggestionsReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>())).Returns(Common.TestResourceHelper.GetFileData("SourceAutoCompleteSuggestions.json"));
            _mockAccessCodeProvider.Setup(x => x.GetFreeAccessCodes(It.IsAny<int>())).Returns(new List<string> { "_FREE_" });
            _mockAccessCodeProvider.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(new AccessCodeDetail { AccessCodes = new List<string> { "KLU_NJ_NW" } });
            _mockExcludedPublicSourceAccessProvider.Setup(x => x.GetExcludedPublicSourceByCompany(It.IsAny<int>())).Returns(ExcludedPublicSourceDetails);

            //Act
            var actual = _target.GetTextSearchSuggestions(autoCompleteSuggestionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.IsNotNull(actual.ElementAt(0).AutoCompleteSuggestions);
            Assert.AreEqual(10, actual.ElementAt(0).AutoCompleteSuggestions.Count);
            Assert.AreEqual("SOURCE", actual.ElementAt(0).Name);
            Assert.AreEqual("AUTOCOMPLETE_SOURCE_000003156", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(0).Id);
            Assert.AreEqual("Brand & Brandweer", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("q=&fq=Source:Brand+%26+Brandweer", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(0).SearchBehavior);
            Assert.AreEqual("AUTOCOMPLETE_SOURCE_000002900", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(1).Id);
            Assert.AreEqual("Brandweer", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(1).Suggestion);
            Assert.AreEqual("q=&fq=Source:Brandweer", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(1).SearchBehavior);
            Assert.IsNotNull(actual.ElementAt(1).AutoCompleteSuggestions);
            Assert.AreEqual(2, actual.ElementAt(1).AutoCompleteSuggestions.Count);
            Assert.AreEqual("SERIES", actual.ElementAt(1).Name);
            Assert.AreEqual("AUTOCOMPLETE_SERIES_000000045", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(0).Id);
            Assert.AreEqual("Fed Fiscale Brochures", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("q=&fq=Sources:Fed+Fiscale+Brochures", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(0).SearchBehavior);
            Assert.AreEqual("AUTOCOMPLETE_SERIES_000000168", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(1).Id);
            Assert.AreEqual("Sociaalrechtelijke Brochures", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(1).Suggestion);
            Assert.AreEqual("q=&fq=Sources:Sociaalrechtelijke+Brochures", actual.ElementAt(1).AutoCompleteSuggestions.ElementAt(1).SearchBehavior);
        }

        /// <summary>
        /// Scenario: Test "GetTextSearchSuggestions" method.
        /// Expectation: Result should returns text auto complete suggestions for recent searches. 
        ///</summary>
        [TestMethod]
        public void GetTextSearchSuggestionsWithOnlyRecentSearchSuggestionsTest()
        {
            //Arrange
            var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
            {
                SearchText = "aw",
                UserId = 1,
                CompanyId = 1,
                IsSourceRequest = false
            };
            _mockTextSearchAutoCompleteSuggestionsReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>())).Returns("[]");
            _mockAccessCodeProvider.Setup(x => x.GetFreeAccessCodes(It.IsAny<int>())).Returns(new List<string> { "_FREE_" });
            _mockAccessCodeProvider.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(new AccessCodeDetail { AccessCodes = new List<string> { "KLU_NJ_NW" } });
            _mockRecentSearchRepository.Setup(x => x.GetRecentSearchSuggestionsByUserId(autoCompleteSuggestionRequest.UserId, autoCompleteSuggestionRequest.SearchText, ConfigurationParameter.MaxRecentSearchesShownInAutoComplete)).Returns(new List<string> { "AW", "AWBZ" }); _mockExcludedPublicSourceAccessProvider.Setup(x => x.GetExcludedPublicSourceByCompany(It.IsAny<int>())).Returns(ExcludedPublicSourceDetails);

            //Act
            var actual = _target.GetTextSearchSuggestions(autoCompleteSuggestionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.IsNotNull(actual.ElementAt(0).AutoCompleteSuggestions);
            Assert.AreEqual(2, actual.ElementAt(0).AutoCompleteSuggestions.Count);
            Assert.AreEqual("RECENT_SEARCHES", actual.ElementAt(0).Name);
            Assert.AreEqual("AW", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("q=AW", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(0).SearchBehavior);
            Assert.AreEqual("AWBZ", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(1).Suggestion);
            Assert.AreEqual("q=AWBZ", actual.ElementAt(0).AutoCompleteSuggestions.ElementAt(1).SearchBehavior);
            _mockTextSearchAutoCompleteSuggestionsReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetLawSuggestions" method with empty search law.
        /// Expectation: Result should be empty. 
        ///</summary>
        [TestMethod]
        public void GetLawSuggestionsWithEmptySearchTextTest()
        {
            //Act
            var actual = _target.GetLawSuggestions(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLawSuggestions" method with empty suggestions.
        /// Expectation: Result should be empty. 
        ///</summary>
        [TestMethod]
        public void GetLawSuggestionsWithEmptySuggestionsTest()
        {
            //Arrange
            _mockTextSearchAutoCompleteSuggestionsReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>())).Returns(string.Empty);

            //Act
            var actual = _target.GetLawSuggestions("kl");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLawSuggestions" method.
        /// Expectation: Result should returns law auto complete suggestions. 
        ///</summary>
        [TestMethod]
        public void GetLawSuggestionsTest()
        {
            //Arrange
            _mockTextSearchAutoCompleteSuggestionsReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<NameValueCollection>())).Returns(Common.TestResourceHelper.GetFileData("LawAutoCompleteSuggestions.json"));
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LawSearchAutoCompleteParams, It.IsAny<string>())).Returns("requestType=NL_LAW%2CNL_LAW_ARTICLE&amp;lithGroupLimit=8&amp;sortFields=score+desc%2CFreq+desc%2CAutoComplete+asc&amp;groupField=Type&amp;fields=AutoComplete&amp;groupOrder=NL_LAW%2CNL_LAW_ARTICLE");

            //Act
            var actual = _target.GetLawSuggestions("aw");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(7, actual.Count);
            Assert.AreEqual("Awb, AWR, BFB", actual.ElementAt(0));
            Assert.AreEqual("Awb", actual.ElementAt(1));
            Assert.AreEqual("AWR", actual.ElementAt(2));
            Assert.AreEqual("AW", actual.ElementAt(3));
            Assert.AreEqual("Awb deels buiten toepassing", actual.ElementAt(4));
            Assert.AreEqual("Aanmaning tot betaling Awb", actual.ElementAt(5));
            Assert.AreEqual("Administratieve rechten Awb", actual.ElementAt(6));
        }

        #endregion

        #region MyRegion

        /// <summary>
        /// Gets the excluded public source details.
        /// </summary>
        /// <value>
        /// The excluded public source details.
        /// </value>
        private static ICollection<string> ExcludedPublicSourceDetails =>
            new List<string> {
                "Autoriteit Consument & Markt (ACM)",
                "Autoriteit Financiële Markten (AFM)"
            };

        #endregion

    }
}
