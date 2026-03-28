using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Awareness;
using LI.Web.Controllers.Search;
using LI.Web.Core.General;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Search
{
    /// <summary>
    /// Test class for ReplayAlerts controller
    /// </summary>
    [TestClass]
    public class ReplayAlertsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private ReplayAlertsController _target;

        /// <summary>
        /// The view identifier
        /// </summary>
        private const string ViewId = "dc86c309-de67-41be-ae5c-0976ffc36fea";
        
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
            _target = new ReplayAlertsController
            {
                AlertService = MockAlertServiceProxy
            };
            SubSiteManager.UserSettingService = MockUserSettingServiceProxy;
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
        /// Scenario: Perform replay alert. This will call default action of controller and redirect to dossier result
        /// Expectation: Result should not be null. Redirect Url should not be null and same as expected url for dossier result.
        /// </summary>
        [TestMethod]
        public void IndexWithValidViewIdForDossierAlertTest()
        {
            //Arrange
            ArrangeData();
            MockAlertServiceProxy.Expect(x => x.AuthenticateAlertReplay(null)).Return(AuthenticateAlertReplayForDossierSuccessResponse).IgnoreArguments();
            const string expectedUrl = "~/DossierResults?stype=ra&viewid=dc86c309-de67-41be-ae5c-0976ffc36fea";
            
            //Act
            var actual = _target.Index(ViewId) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match for dossier result");
        }

        /// <summary>
        /// Scenario: Perform replay alert. This will call default action of controller and redirect to search result
        /// Expectation: Result should not be null. Redirect Url should not be null and same as expected url for search result.
        /// </summary>
        [TestMethod]
        public void IndexWithValidViewIdTest()
        {
            //Arrange
            ArrangeData();
            MockAlertServiceProxy.Expect(x => x.AuthenticateAlertReplay(null)).Return(AuthenticateAlertReplayForSuccessResponse).IgnoreArguments();
            const string expectedUrl = "~/search?viewId=dc86c309-de67-41be-ae5c-0976ffc36fea";

            //Act
            var actual = _target.Index(ViewId) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match for search result");
        }

        /// <summary>
        /// Scenario: Perform replay alert. This will call default action of controller and redirect to error page due to no access.
        /// Expectation: Result should not be null. Redirect Url should not be null and same as expected url for error page with replay alert denied.
        /// </summary>
        [TestMethod]
        public void IndexWithNoAccessTest()
        {
            //Arrange
            ArrangeData();
            MockAlertServiceProxy.Expect(x => x.AuthenticateAlertReplay(null)).Return(AuthenticateAlertReplayForNoAccessResponse).IgnoreArguments();
            const string expectedUrl = "~/AppError?type=ReplayAlertDenied";

            //Act
            var actual = _target.Index(ViewId) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match for error page with no access");
        }

        /// <summary>
        /// Scenario: Perform replay alert. This will call default action of controller and redirect to error page due to data unavailable.
        /// Expectation: Result should not be null. Redirect Url should not be null and same as expected url for error page with data unavailable.
        /// </summary>
        [TestMethod]
        public void IndexWithDataUnavailableTest()
        {
            //Arrange
            ArrangeData();
            MockAlertServiceProxy.Expect(x => x.AuthenticateAlertReplay(null)).Return(null).IgnoreArguments();
            const string expectedUrl = "~/AppError?type=ReplayAlertDataUnavailable";

            //Act
            var actual = _target.Index(ViewId) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match for error page with data unavailable");
        }

        /// <summary>
        /// Scenario: Perform replay alert. This will call default action of controller and redirect to error page due to invalid viewId.
        /// Expectation: Result should not be null. Redirect Url should not be null and same as expected url for error page with invalid viewId.
        /// </summary>
        [TestMethod]
        public void IndexWithInvalidViewIdTest()
        {
            //Arrange
            ArrangeData();
            MockAlertServiceProxy.Expect(x => x.AuthenticateAlertReplay(null)).Return(null).IgnoreArguments();
            const string expectedUrl = "~/AppError?type=InvalidQueryStringValue";

            //Act
            var actual = _target.Index(string.Empty) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match for error page with invalid viewId");
        }

        /// <summary>
        /// Scenario: Perform replay alert. This will call default action of controller and redirect to new search result page
        /// Expectation: Result should not be null. Redirect Url should not be null and same as expected url for search page.
        /// </summary>
        [TestMethod]
        public void IndexWithValidViewIdAndNewSearchPageAlertTest()
        {
            //Arrange
            ArrangeData();
            MockAlertServiceProxy.Expect(x => x.AuthenticateAlertReplay(null)).Return(AuthenticateNewSearchPageAlertReplayForSuccessResponse).IgnoreArguments();
            const string expectedUrl = "~/search?viewId=dc86c309-de67-41be-ae5c-0976ffc36fea";

            //Act
            var actual = _target.Index(ViewId) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Url should not be null");
            Assert.AreEqual(expectedUrl, actual.Url);
        }
        
        /// <summary>
        /// Arranges the data.
        /// </summary>
        private void ArrangeData()
        {
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationList).IgnoreArguments();
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetailAfterSiteSelection(0, 0)).Return(TestData.UserSessionDetailAfterSiteSelectionData()).IgnoreArguments();
            _target.RouteData.Values["site"] = "TI";
        }

        /// <summary>
        /// Scenario: Perform replay alert. This will call default action of controller and redirect to source result
        /// Expectation: Result should not be null. Redirect Url should not be null and same as expected url for source result.
        /// </summary>
        [TestMethod]
        public void IndexWithValidViewIdForSourceAndCatalogAlertReplayTest()
        {
            //Arrange
            ArrangeData();
            MockAlertServiceProxy.Expect(x => x.AuthenticateAlertReplay(null)).Return(AuthenticateSourceAndCatalogAlertReplayForSuccessResponse).IgnoreArguments();
            const string expectedUrl = "~/sources?viewId=dc86c309-de67-41be-ae5c-0976ffc36fea";

            //Act
            var actual = _target.Index(ViewId) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match for search result");
        }

        /// <summary>
        /// Scenario: Perform library alert replay alert. This will call default action of controller and redirect to library shop module
        /// Expectation: Result should not be null. Redirect Url should not be null and same as library alert shop module.
        /// </summary>
        [TestMethod]
        public void LibraryAlertReplayTest()
        {
            //Arrange
            ArrangeData();
            MockAlertServiceProxy.Expect(x => x.AuthenticateAlertReplay(null)).Return(LibraryAlertReplayResponse).IgnoreArguments();
            const string expectedUrl = "~/administrator/library/order?viewId=dc86c309-de67-41be-ae5c-0976ffc36fea";

            //Act
            var actual = _target.Index(ViewId) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match for search result");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the authenticate alert replay for success response.
        /// </summary>
        /// <value>
        /// The authenticate alert replay for success response.
        /// </value>
        private static AuthenticateAlertReplayResponse AuthenticateAlertReplayForSuccessResponse
        {
            get
            {
                var response = new AuthenticateAlertReplayResponse
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.Basic
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the authenticate new search page alert replay for success response.
        /// </summary>
        /// <value>
        /// The authenticate new search page alert replay for success response.
        /// </value>
        private static AuthenticateAlertReplayResponse AuthenticateNewSearchPageAlertReplayForSuccessResponse
        {
            get
            {
                var response = new AuthenticateAlertReplayResponse
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.Basic
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the authenticate alert replay for dossier success response.
        /// </summary>
        /// <value>
        /// The authenticate alert replay for dossier success response.
        /// </value>
        private static AuthenticateAlertReplayResponse AuthenticateAlertReplayForDossierSuccessResponse
        {
            get
            {
                var response = new AuthenticateAlertReplayResponse
                {
                    SearchType = SearchType.Dossier,
                    Status = ResponseStatus.Success
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the authenticate alert replay for no access response.
        /// </summary>
        /// <value>
        /// The authenticate alert replay for no access response.
        /// </value>
        private static AuthenticateAlertReplayResponse AuthenticateAlertReplayForNoAccessResponse
        {
            get
            {
                var response = new AuthenticateAlertReplayResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the authenticate source and catalog alert replay for success response.
        /// </summary>
        /// <value>
        /// The authenticate source and catalog alert replay for success response.
        /// </value>
        private static AuthenticateAlertReplayResponse AuthenticateSourceAndCatalogAlertReplayForSuccessResponse
        {
            get
            {
                var response = new AuthenticateAlertReplayResponse
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.SourceAndCatalog
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the library alert replay response.
        /// </summary>
        /// <value>
        /// The library alert replay response.
        /// </value>
        private static AuthenticateAlertReplayResponse LibraryAlertReplayResponse
        {
            get
            {
                var response = new AuthenticateAlertReplayResponse
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.Library
                };
                return response;
            }
        }

        #endregion
    }
}