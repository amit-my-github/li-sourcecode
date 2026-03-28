using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Web.Controllers.Common;
using LI.Web.Core.General;
using LI.Web.Core.Logging;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Permalink controller test class
    /// </summary>
    [TestClass]
    public class PermalinkControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private PermalinkController _target;

        /// <summary>
        /// The mock visited source
        /// </summary>
        private IVisitedSource _mockVisitedSource;
        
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
            _mockVisitedSource = MockRepository.GenerateMock<IVisitedSource>();
            _target = new PermalinkController
            {
                SourceService = MockSearchSourceServiceProxy,
                NoteService = MockNoteServiceProxy,
                HomepageSourceService = MockHomepageSourceServiceProxy,
                VisitedSource = _mockVisitedSource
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

        #region Method

        /// <summary>
        /// Scenario: When user opens permalinks enable source from personal home page
        /// Expectation: User will redirect to document page
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            SessionManager.LogVisitedDocumentAndSource = true;

            const string url = "?srcfrm=naslag&publisher=Kluwer&source=1001+Juridische+vragen+en+antwoorden&isfromphp=1&url=http%3a%2f%2fwww.kluwer.nl%2fnavigatorPro%2fdisplayUrl.jsp%3furl%3dhttp%253A%252F%252Fwww.kluwer.nl%252Fcl3%252Fapplication-context%252FSOO%252Findex.jsp%253Fgc%253DWKNL-KL-PNP-SOO-GC-MAIN%2526sc%253DWKNL-KL-PNP-SOO-MAIN%2526tocid%253DPUMA%252Fid-c06d06da9666a219db15cf575aff2824%2526toctype%253DINHOUD%2526productId%253DWKNL-KL-PCK-SOO-10176287";
            MockSearchSourceServiceProxy.Expect(x => x.GetUrl(null)).Return(new SourceUrlResponse { Url = url, AllowSearch = false, DisplayCode = "NJ"}).Return(new SourceUrlResponse { Url = url, AllowSearch = false, DisplayCode = "NJ" }).IgnoreArguments();
            MockHomepageSourceServiceProxy.Expect(x => x.AddUnpinnedSource(null)).IgnoreArguments();
            _mockVisitedSource.Expect(x => x.LogUsageForVisitedSource(new List<string> { "NJ" })).IgnoreArguments();
            var request = new PermalinkRequest
            {
                PublicationTitleId = 737,
                IsOpenFromPersonalHomepage = true,
                Source = "NJ"
            };
            const string expectedUrl = "~/documents" + url;

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "View result is  null");
            Assert.AreEqual(expectedUrl, actual.Url);
            _mockVisitedSource.VerifyAllExpectations();
        }
        
        /// <summary>
        /// Scenario: When user opens permalinks enable source from personal home page when allow search is true.
        /// Expectation: User will redirect to new search result page.
        /// </summary>
        [TestMethod]
        public void IndexWithAllowSearchTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            SessionManager.LogVisitedDocumentAndSource = true;
            
            MockSearchSourceServiceProxy.Expect(x => x.GetUrl(null)).Return(new SourceUrlResponse { Url = string.Empty }).Return(new SourceUrlResponse { AllowSearch = true, DisplayCode = "NJ" }).IgnoreArguments();
            var request = new PermalinkRequest
            {
                PublicationTitleId = 737,
                IsOpenFromPersonalHomepage = true,
                Source = "NJ"
            };
            const string expectedUrl = "~/search?st=ss&source=NJ";

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "View result is  null");
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: When user pass title id of source note which he does not has any access
        /// Expectation: User will redirect to app error page with no found or no access msg
        /// </summary>
        [TestMethod]
        public void IndexWithNoAccessTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            
            MockSearchSourceServiceProxy.Expect(x => x.GetUrl(null)).Return(null).IgnoreArguments();
            var request = new PermalinkRequest
            {
                PublicationTitleId = 945,
                IsOpenFromPersonalHomepage = true
            };
            const string expectedUrl = "~/AppError?type=NotFoundOrNoAccess";

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "View result is  null");
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: When user passes uuid of dossier note
        /// Expectation: User will redirect to dossier page and opens dossier note lightbox
        /// </summary>
        [TestMethod]
        public void IndexWithDossierNoteIdTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            
            MockNoteServiceProxy.Expect(x => x.GetDossierNoteDetailsForPermalink(null)).Return(TestData.DossierNoteDetailsForPermalinkResponse).IgnoreArguments();
            var request = new PermalinkRequest
            {
                DossierNoteUuid = "3c00aaee-18ec-4739-8748-784c847e2b38"
            };
            const string expectedUrl = "~/Dossiers/1950?noteid=3054";

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "View result is  null");
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: When user pass uuid of dossier note which he does not has any access
        /// Expectation: User will redirect to app error page with no found or no access msg
        /// </summary>
        [TestMethod]
        public void IndexWithNoAccessDossierNoteIdTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            
            MockNoteServiceProxy.Expect(x => x.GetDossierNoteDetailsForPermalink(null)).Return(TestData.DossierNoteDetailsForPermalinkWithNoAccessResponse).IgnoreArguments();
            var request = new PermalinkRequest
            {
                DossierNoteUuid = "955c6e0b-2849-4d3f-9ab3-cdc438186317"
            };
            const string expectedUrl = "~/AppError?type=NotFoundOrNoAccess";

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "View result is  null");
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: When user pass invalid permalink url
        /// Expectation: User will redirect to app error page with invalid permalink msg
        /// </summary>
        [TestMethod]
        public void IndexWithInvalidPermalinkTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            
            MockNoteServiceProxy.Expect(x => x.GetDossierNoteDetailsForPermalink(null)).Return(TestData.DossierNoteDetailsForPermalinkWithNoAccessResponse).IgnoreArguments();
            var request = new PermalinkRequest();
            const string expectedUrl = "~/AppError?type=InvalidParmalinkUrl";

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "View result is  null");
            Assert.AreEqual(expectedUrl, actual.Url);
        }

        /// <summary>
        /// Scenario: Test Index action method with annotation id
        /// Expectation: User will redirect to document page
        /// </summary>
        [TestMethod]
        public void IndexWithAnnotationIdTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            SessionManager.LogVisitedDocumentAndSource = true;

            const string url = "?treesource=Klantbelang+Centraal+-+druk%3a+1+-+2012&isdigibieb=1&pn=112&aid=c11052af-78a8-fbaf-7a7e-cf1b61ffdc49";
            MockSearchSourceServiceProxy.Expect(x => x.GetUrl(null)).Return(new SourceUrlResponse { Url = url, AllowSearch = false, DisplayCode = "Klantbelang Centraal - druk: 1 - 2012" }).IgnoreArguments();
            MockHomepageSourceServiceProxy.Expect(x => x.AddUnpinnedSource(null)).IgnoreArguments();
            _mockVisitedSource.Expect(x => x.LogUsageForVisitedSource(new List<string> { "Klantbelang Centraal - druk: 1 - 2012" })).IgnoreArguments();
            var request = new PermalinkRequest
            {
                PublicationTitleId = 11018,
                PageNumber = 112,
                AnnotationId = "c11052af-78a8-fbaf-7a7e-cf1b61ffdc49"
            };
            const string expectedUrl = "~/documents" + url;

            //Act
            var actual = _target.Index(request) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.Url);
            _mockVisitedSource.VerifyAllExpectations();
        }

        #endregion
    }
}
