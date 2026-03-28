using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Content;
using LI.Web.Controllers.PublicPage;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.PublicPage
{
    /// <summary>
    /// Test Class for website tour overview controller
    /// </summary>
    [TestClass]
    public class WebsiteTourOverviewControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        ///  The target controller
        /// </summary>
        private WebsiteTourOverviewController _target;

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
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new WebsiteTourOverviewController
            {
                WebsiteTourService = MockWebsiteTourServiceProxy,
                WebContentService = MockWebContentServiceProxy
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

        #region Test methods

        /// <summary>
        /// Scenario: Test Index action.
        /// Expectation: Method should return introduction text and a list of tours category.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKeys(new List<string> { ContentKey.WebsiteTourOverviewIntroductionText })).Return(IntroductionText).IgnoreArguments();
            MockWebsiteTourServiceProxy.Expect(x => x.GetTours()).Return(Tours()).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as WebsiteTourPageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(5, viewModel.Tours.Count);
            Assert.AreEqual(IntroductionText[ContentKey.WebsiteTourOverviewIntroductionText],viewModel.Content);
        }

        /// <summary>
        /// Scenario: Test Index action.
        /// Expectation: Method should return bad request.
        /// </summary>
        [TestMethod]
        public void IndexWithNullResponseTest()
        {
            //Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKeys(new List<string> { ContentKey.WebsiteTourOverviewIntroductionText })).Return(IntroductionText).IgnoreArguments();
            MockWebsiteTourServiceProxy.Expect(x => x.GetTours()).Return(null).IgnoreArguments();

            //Act
            var actual = _target.Index() as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test get tours by category action.
        /// Expectation: Method should return a list of tours of particular category.
        /// </summary>
        [TestMethod]
        public void GetToursByCategoryTest()
        {
            //Arrange
            const int userId = 1;
            const string code = "MAIN_PAGE";
            MockWebsiteTourServiceProxy.Expect(x => x.GetToursByCategory(userId, code)).Return(SearchTours()).IgnoreArguments();

            //Act
            var actual = _target.GetToursByCategory(code) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as WebsiteTourPageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(1, viewModel.Tours.Count);
        }

        /// <summary>
        /// Scenario: Test get tours by category action.
        /// Expectation: Method should return bad request.
        /// </summary>
        [TestMethod]
        public void GetToursByCategoryWithNullResponseTest()
        {
            //Arrange
            const int userId = 1;
            string code = "MAIN_PAGE1";
            MockWebsiteTourServiceProxy.Expect(x => x.GetToursByCategory(userId, code)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetToursByCategory(code) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for tour is enable.
        /// Expectation: Result should be true for active tour.
        /// </summary>
        [TestMethod]
        public void IsActiveTourTest()
        {
            //Arrange
            const bool expected = true;
            MockWebsiteTourServiceProxy.Expect(x => x.IsActiveTour(WebsiteTourCode.Search)).Return(true);

            //Act
            var actual = _target.IsActiveTour(WebsiteTourCode.Search);

            //Assert
            var actualresult = actual as JsonResult;
            Assert.IsNotNull(actualresult, "Result should not be null");
            Assert.AreEqual(expected, actualresult.Data);
        }


        /// <summary>
        /// Scenario: Test method for tour is disable.
        /// Expectation: Result should be false it.
        /// </summary>
        [TestMethod]
        public void IsActiveTourDisableTest()
        {
            //Arrange
            const bool expected = false;
            MockWebsiteTourServiceProxy.Expect(x => x.IsActiveTour(WebsiteTourCode.AlertPage)).Return(false);

            //Act
            var actual = _target.IsActiveTour(WebsiteTourCode.AlertPage);

            //Assert
            var actualresult = actual as JsonResult;
            Assert.IsNotNull(actualresult, "Result should not be null");
            Assert.AreEqual(expected, actualresult.Data);
        }
        #endregion

        #region TestData

        /// <summary>
        /// Gets the tours.
        /// </summary>
        /// <value>
        /// The tours.
        /// </value>
        private static ICollection<WebsiteTourVisitDetail> Tours()
        {
            return new List<WebsiteTourVisitDetail>
            {
                new WebsiteTourVisitDetail
                {
                    Category = WebsiteTourCategory.General, Code = "MAIN_PAGE", TourVisitStartDate = new DateTime(2018, 08, 11), TourVisitEndDate = null
                },
                new WebsiteTourVisitDetail
                {
                    Category = WebsiteTourCategory.Alerts, Code = "MAIN_PAGE", TourVisitStartDate = new DateTime(2018, 07, 11), TourVisitEndDate = null
                },
                new WebsiteTourVisitDetail
                {
                    Category = WebsiteTourCategory.Search, Code = "SEARCH", TourVisitStartDate = new DateTime(2018, 08, 10), TourVisitEndDate = new DateTime(2016, 08, 11)
                },
                new WebsiteTourVisitDetail
                {
                    Category = WebsiteTourCategory.Sources, Code = "MAIN_PAGE", TourVisitStartDate = new DateTime(2018, 07, 10), TourVisitEndDate = null
                },
                new WebsiteTourVisitDetail
                {
                    Category = WebsiteTourCategory.Dossiers, Code = "MAIN_PAGE", TourVisitStartDate = new DateTime(2018, 07, 15), TourVisitEndDate = null
                }
            };
        }

        /// <summary>
        /// Gets the search tours.
        /// </summary>
        /// <value>
        /// The tours.
        /// </value>
        private static ICollection<WebsiteTourVisitDetail> SearchTours()
        {
            return new List<WebsiteTourVisitDetail>
            {
                new WebsiteTourVisitDetail
                {
                    Category = WebsiteTourCategory.General, Code = "SEARCH", TourVisitStartDate = new DateTime(2018, 08, 11), TourVisitEndDate = null
                }
            };
        }

        /// <summary>
        /// Gets the introduction text.
        /// </summary>
        /// <value>
        /// The introduction text.
        /// </value>
        public static Dictionary<string, string> IntroductionText
        {
            get
            {
                var webContent = new Dictionary<string, string>
                {
                    { ContentKey.WebsiteTourOverviewIntroductionText,"this is a dummy content"}
                };
                return webContent;
            }
        }

        #endregion
    }
}