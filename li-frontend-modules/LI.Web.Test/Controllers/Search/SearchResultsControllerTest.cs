using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using LI.Web.Controllers.Search;
using LI.Web.Core.General;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web.Mvc;
using AutoCompleteSuggestion = LI.Model.BusinessModel.Search.AutoCompleteSuggestion;

namespace LI.Web.Test.Controllers.Search
{
    /// <summary>
    /// search result controller test class.
    /// </summary>
    [TestClass]
    public class SearchResultsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SearchResultsController _target;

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
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SearchResultsController
            {
                UserManagementService = MockUserManagementServiceProxy,
                ResultService = MockResultServiceProxy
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
        /// Copies the document information test.
        /// </summary>
        [TestMethod]
        public void CopyDocumentInfoTest()
        {
            //Arrange
            const string docTitle = "2014-2015, - Agenda's Eerste en Tweede Kamer - Tweede Kamer - 26-09-2014";
            const string docUrl = "documents/7208936";
            const string expectedDocUrl = "https://localhost/LIWeb/documents/7208936";

            //Act
            var actual = _target.CopyDocumentInfo(docTitle, docUrl) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CopyDocumentInfoViewModel;
            Assert.IsNotNull(viewModel, "View model is null");
            Assert.AreEqual(docTitle, viewModel.Title);
            Assert.AreEqual(expectedDocUrl, viewModel.Url);
        }

        /// <summary>
        /// Scenario: User is on search result page with basic search type and click on select all checkbox. Then clicks on print icon at bottom of page
        /// Expectation: Method should return view. 
        /// </summary>
        [TestMethod]
        public void PrintResultWithSearchTypeBasicSearchTest()
        {
            //Act
            var actual = _target.PrintResult() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Scenario: User is on dossier overview page and click on share link from dossier preview. Sharing lightbox will display. User selects parts of company radio button and enter search text
        /// Expectation: Selected matching type items will display. 
        /// </summary>
        [TestMethod]
        public void AutoCompleteUserDepartmentListTest()
        {
            //Arrange
            const string query = "IT";
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockUserManagementServiceProxy.Expect(x => x.GetUserAndDepartmentList(string.Empty, 0, string.Empty)).Return(TestData.SharingAutoCompleteData).IgnoreArguments();

            //Act
            var actual = _target.AutoCompleteUserDepartmentList(query, string.Empty) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: When request for validating users email is null.
        /// Expectation: valid email are added in shared list and invalid emails are display in warning. 
        /// </summary>
        [TestMethod]
        public void ValidateBulkUsersEmailsWithNullRequestTest()
        {
            //Act
            var actual = _target.ValidateBulkUsersEmails(null) as JsonNetActionResult;

            //Arrange
            Assert.IsNotNull(actual);
            Assert.IsFalse((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: User is on dossier overview page and click on share link from dossier preview. Sharing light box will display. User selects parts of company radio button and enter bulk emails with semicolon sepreated string
        /// Expectation: valid email are added in shared list and invalid emails are display in warning. 
        /// </summary>
        [TestMethod]
        public void ValidateBulkUsersEmailsTest()
        {
            //Arrange
            var requestModel = TestData.ValidateBulkUserListViewModel;
            var exceptedResult = TestData.ValidateBulkUserListResponse;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            var request = new ValidateUserEmailsRequest { DossierType = requestModel.DossierType, UserId = TestUserData.UserId };
            request.UserEmails.AddRange(requestModel.UserEmails);
            MockUserManagementServiceProxy.Expect(x => x.GetValidatedUsers(request)).IgnoreArguments().Return(TestData.ValidateBulkUserListResponse);

            //Act
            var actual = _target.ValidateBulkUsersEmails(requestModel) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ValidateBulkUsersEmailResults;
            Assert.IsNotNull(model);
            Assert.IsFalse(model.ValidEmails.HasItem());
            Assert.IsTrue(model.InvalidEmails.HasItem());
            Assert.AreEqual(model.InvalidEmails.ElementAt(0), exceptedResult.InvalidEmails.ElementAt(0));
            Assert.AreEqual(model.InvalidEmails.ElementAt(1), exceptedResult.InvalidEmails.ElementAt(1));
            Assert.AreEqual(model.InvalidEmails.ElementAt(2), exceptedResult.InvalidEmails.ElementAt(2));
            Assert.IsTrue(model.ValidUserDetails.HasItem());
            Assert.AreEqual(model.ValidUserDetails.ElementAt(0).UserId, exceptedResult.ValidBulkEmailResponse.ElementAt(0).UserId);
            Assert.AreEqual(model.ValidUserDetails.ElementAt(0).FullName, exceptedResult.ValidBulkEmailResponse.ElementAt(0).FullName);
            Assert.AreEqual(model.ValidUserDetails.ElementAt(0).Email, exceptedResult.ValidBulkEmailResponse.ElementAt(0).Email);
        }

        /// <summary>
        /// Scenario: User enter search term in text box.
        /// Expectation: related search items will display. 
        /// </summary>
        [TestMethod]
        public void TextSearchAutoCompleteSuggestionsWithSearchResultTest()
        {
            //Arrange
            const string query = "aw";
            SessionManager.UserId = TestUserData.UserId;
            var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
            {
                SearchText = query,
                UserId = TestUserData.UserId,
                CompanyId = TestUserData.CompanyId,
                IsSourceRequest = false
            };
            MockResultServiceProxy.Expect(x => x.GetTextSearchAutoCompleteSuggestions(autoCompleteSuggestionRequest)).Return(AutoCompleteGroups).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);

            //Act
            var actual = _target.TextSearchAutoCompleteSuggestions(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as TextSearchAutoCompleteResults;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Suggestions);
            var suggestions = model.Suggestions as List<TextSearchAutoCompleteGroup>;
            Assert.IsNotNull(suggestions);
            Assert.AreEqual(5, suggestions.Count);
            Assert.AreEqual(AutoCompleteCategory.Thesaurus, suggestions[0].Name);
            Assert.AreEqual("", suggestions[0].Label);
            Assert.IsNotNull(suggestions[0].AutoCompleteSuggestions);
            Assert.AreEqual("AUTOCOMPLETE_DOC_REF_000011101", suggestions[0].AutoCompleteSuggestions.ElementAt(0).Id);
            Assert.AreEqual("AWR", suggestions[0].AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual(AutoCompleteCategory.LawArticle, suggestions[1].Name);
            Assert.AreEqual("Wetsartikel", suggestions[1].Label);
            Assert.IsNotNull(suggestions[1].AutoCompleteSuggestions);
            Assert.AreEqual("AUTOCOMPLETE_DOC_REF_000042154", suggestions[1].AutoCompleteSuggestions.ElementAt(1).Id);
            Assert.AreEqual("Woon- en vestigingsplaats Awr", suggestions[1].AutoCompleteSuggestions.ElementAt(1).Suggestion);
            Assert.IsNotNull(suggestions[1].AutoCompleteSuggestions);
            Assert.AreEqual(2, suggestions[2].AutoCompleteSuggestions.Count);
            Assert.AreEqual(AutoCompleteCategory.RecentSearches, suggestions[2].Name);
            Assert.AreEqual("AW", suggestions[2].AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("q=AW", suggestions[2].AutoCompleteSuggestions.ElementAt(0).SearchBehavior);
            Assert.AreEqual("AWBZ", suggestions[2].AutoCompleteSuggestions.ElementAt(1).Suggestion);
            Assert.AreEqual("q=AWBZ", suggestions[2].AutoCompleteSuggestions.ElementAt(1).SearchBehavior);
            Assert.IsNotNull(suggestions[3].AutoCompleteSuggestions);
            Assert.AreEqual(3, suggestions[3].AutoCompleteSuggestions.Count);
            Assert.AreEqual(AutoCompleteCategory.SourceTitle, suggestions[3].Name);
            Assert.AreEqual("Aansprakelijkheid, Verzekering & Schade (AV&S)", suggestions[3].AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("source-123", suggestions[3].AutoCompleteSuggestions.ElementAt(0).SourceId);
            Assert.AreEqual(SourceType.Digibieb, suggestions[3].AutoCompleteSuggestions.ElementAt(0).SourceType);
            Assert.AreEqual("Acountantspraktijk", suggestions[3].AutoCompleteSuggestions.ElementAt(1).Suggestion);
            Assert.AreEqual("source-567", suggestions[3].AutoCompleteSuggestions.ElementAt(1).SourceId);
            Assert.AreEqual(SourceType.Digibieb, suggestions[3].AutoCompleteSuggestions.ElementAt(1).SourceType);
            Assert.AreEqual("AWR", suggestions[3].AutoCompleteSuggestions.ElementAt(2).Suggestion);
            Assert.AreEqual("9510905", suggestions[3].AutoCompleteSuggestions.ElementAt(2).SourceId);
            Assert.AreEqual(SourceType.Internal, suggestions[3].AutoCompleteSuggestions.ElementAt(2).SourceType);
            Assert.IsNotNull(suggestions[4].AutoCompleteSuggestions);
            Assert.AreEqual(2, suggestions[4].AutoCompleteSuggestions.Count);
            Assert.AreEqual(AutoCompleteCategory.InView, suggestions[4].Name);
            Assert.AreEqual("INVIEW_007919455", suggestions[4].AutoCompleteSuggestions.ElementAt(0).Id);
            Assert.AreEqual("Toepasselijkheid Titel 5.2 Awb", suggestions[4].AutoCompleteSuggestions.ElementAt(0).Suggestion);
            Assert.AreEqual("https://legal.inview.nl/document/idddb7571b4cbfc7f54438eeb01a21df99?idp=LegalIntelligence", suggestions[4].AutoCompleteSuggestions.ElementAt(0).Url);
            Assert.AreEqual("q=Toepasselijkheid+Titel+5.2+Awb", suggestions[4].AutoCompleteSuggestions.ElementAt(0).SearchBehavior);
        }

        /// <summary>
        /// Scenario: User enter search term in text box.
        /// Expectation: search result will be null. 
        /// </summary>
        [TestMethod]
        public void TextSearchAutoCompleteSuggestionsWithNullSearchResultTest()
        {
            //Arrange
            const string query = "aw";
            var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
            {
                SearchText = query,
                UserId = TestUserData.UserId,
                CompanyId = TestUserData.CompanyId,
                IsSourceRequest = false
            };
            MockResultServiceProxy.Expect(x => x.GetTextSearchAutoCompleteSuggestions(autoCompleteSuggestionRequest)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.TextSearchAutoCompleteSuggestions(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as TextSearchAutoCompleteResults;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Suggestions);
            Assert.AreEqual(0, model.Suggestions.Count);
        }

        /// <summary>
        /// Scenario: Test AutoCompleteUserDepartmentList method when company type is alumni
        /// Expectation: Result should be null. 
        /// </summary>
        [TestMethod]
        public void AutoCompleteUserDepartmentListWhenAlumniCompanyTest()
        {
            //Arrange
            const string query = "IT";
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyType = CompanyType.Alumni;

            //Act
            var actual = _target.AutoCompleteUserDepartmentList(query, string.Empty) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the auto complete groups.
        /// </summary>
        /// <value>
        /// The auto complete groups.
        /// </value>
        public static ICollection<AutoCompleteGroup> AutoCompleteGroups
        {
            get
            {
                var autoCompleteGroups = new List<AutoCompleteGroup>();

                var autoCompleteGroup = new AutoCompleteGroup
                {
                    Name = AutoCompleteCategory.Thesaurus
                };
                var autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_DOC_REF_000011101",
                    Suggestion = "AWR"
                };
                var autoCompleteSuggestions = new List<AutoCompleteSuggestion> { autoCompleteSuggestion };
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_DOC_REF_000010470",
                    Suggestion = "AW"
                };
                autoCompleteSuggestions.Add(autoCompleteSuggestion);
                autoCompleteGroup.AutoCompleteSuggestions.AddRange(autoCompleteSuggestions);
                autoCompleteGroups.Add(autoCompleteGroup);

                autoCompleteGroup = new AutoCompleteGroup
                {
                    Name = AutoCompleteCategory.LawArticle
                };
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_DOC_REF_000042152",
                    Suggestion = "Begripsbepalingen Awr"
                };
                autoCompleteSuggestions = new List<AutoCompleteSuggestion> { autoCompleteSuggestion };
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_DOC_REF_000042154",
                    Suggestion = "Woon- en vestigingsplaats Awr"
                };
                autoCompleteSuggestions.Add(autoCompleteSuggestion);
                autoCompleteGroup.AutoCompleteSuggestions.AddRange(autoCompleteSuggestions);
                autoCompleteGroups.Add(autoCompleteGroup);

                autoCompleteGroup = new AutoCompleteGroup
                {
                    Name = AutoCompleteCategory.RecentSearches
                };
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Suggestion = "AW",
                    SearchBehavior = "q=AW"
                };
                autoCompleteSuggestions = new List<AutoCompleteSuggestion> { autoCompleteSuggestion };
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Suggestion = "AWBZ",
                    SearchBehavior = "q=AWBZ"
                };
                autoCompleteSuggestions.Add(autoCompleteSuggestion);
                autoCompleteGroup.AutoCompleteSuggestions.AddRange(autoCompleteSuggestions);
                autoCompleteGroups.Add(autoCompleteGroup);

                autoCompleteGroup = new AutoCompleteGroup
                {
                    Name = AutoCompleteCategory.SourceTitle
                };
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_DOC_REF_000042152",
                    Suggestion = "Aansprakelijkheid, Verzekering & Schade (AV&S)",
                    SourceId = "source-123",
                    SourceType = SourceType.Digibieb
                };
                autoCompleteSuggestions = new List<AutoCompleteSuggestion> { autoCompleteSuggestion };
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_DOC_REF_000042154",
                    Suggestion = "Acountantspraktijk",
                    SourceId = "source-567",
                    SourceType = SourceType.Digibieb
                };
                autoCompleteSuggestions.Add(autoCompleteSuggestion);
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "AUTOCOMPLETE_DOC_REF_000042156",
                    Suggestion = "AWR",
                    SourceId = "9510905",
                    SourceType = SourceType.Internal
                };
                autoCompleteSuggestions.Add(autoCompleteSuggestion);
                autoCompleteGroup.AutoCompleteSuggestions.AddRange(autoCompleteSuggestions);
                autoCompleteGroups.Add(autoCompleteGroup);

                autoCompleteGroup = new AutoCompleteGroup
                {
                    Name = AutoCompleteCategory.InView
                };
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "INVIEW_007919455",
                    Suggestion = "Toepasselijkheid Titel 5.2 Awb",
                    Url = "https://legal.inview.nl/document/idddb7571b4cbfc7f54438eeb01a21df99?idp=LegalIntelligence",
                    SearchBehavior = "q=Toepasselijkheid+Titel+5.2+Awb"
                };
                autoCompleteSuggestions = new List<AutoCompleteSuggestion> { autoCompleteSuggestion };
                autoCompleteSuggestion = new AutoCompleteSuggestion
                {
                    Id = "INVIEW_007913601",
                    Suggestion = "Wegens beroep doen op AWGB",
                    Url = "https://legal.inview.nl/document/id2d917d4492b02e9a16f173228e4f6bce?idp=LegalIntelligence",
                    SearchBehavior = "q=Wegens+beroep+doen+op+AWGB"
                };
                autoCompleteSuggestions.Add(autoCompleteSuggestion);
                autoCompleteGroup.AutoCompleteSuggestions.AddRange(autoCompleteSuggestions);
                autoCompleteGroups.Add(autoCompleteGroup);

                return autoCompleteGroups;
            }
        }

        #endregion

    }
}