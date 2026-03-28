using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Content;
using LI.Web.Areas.Administrator.Controllers.Content;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Content
{
    /// <summary>
    /// Test class for Website tour controller 
    /// </summary>
    [TestClass]
    public class WebsiteToursControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private WebsiteToursController _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new WebsiteToursController
            {
                WebsiteTourServiceProxy = MockWebsiteTourServiceProxy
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

        #region Methods

        /// <summary>
        /// Scenario: Test Index action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test the get website tours action.
        /// Expectation: Website tours list should not be null.
        /// </summary>
        [TestMethod]
        public void GetWebsiteToursTest()
        {
            //Arrange
            MockWebsiteTourServiceProxy.Expect(x => x.GetWebsiteTours(0)).Return(WebsiteTourListResponse);

            //Act
            var actual = _target.GetWebsiteTours(0) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var websiteToursItems = jsonToken.GetObject<List<WebsiteTour>>("WebsiteTours");
            Assert.AreEqual(WebsiteTourListResponse.TotalResult, jsonToken.GetObject<int>("TotalResult"));
            Assert.AreEqual(WebsiteTourListResponse.WebsiteTours.Count, websiteToursItems.Count);
        }

        /// <summary>
        /// Scenario: Test the loads the edit website tour light box.
        /// Expectation: the partial view edit website tour and  Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadEditWebsiteTourLightBoxTest()
        {
            //Arrange
            var websiteToursSettingViewModel = new WebsiteToursSettingViewModel
            {
                Id = 1, Code = WebsiteTourCode.MainPage, StartDate = new DateTime(2018, 07, 12, 00, 00, 00), Category = WebsiteTourCategory.General, IsNewFeature = false, AutoTrigger = false,
                IsEnabled = true
            };

            // Act
            var actual = _target.LoadEditWebsiteTourLightBox(websiteToursSettingViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as WebsiteToursSettingViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(websiteToursSettingViewModel.Id, viewModel.Id);
            Assert.AreEqual(websiteToursSettingViewModel.StartDate, viewModel.StartDate);
            Assert.AreEqual(websiteToursSettingViewModel.Code, viewModel.Code);
            Assert.AreEqual(websiteToursSettingViewModel.Category, viewModel.Category);
            Assert.AreEqual(websiteToursSettingViewModel.IsNewFeature, viewModel.IsNewFeature);
            Assert.AreEqual(websiteToursSettingViewModel.AutoTrigger, viewModel.AutoTrigger);
            Assert.AreEqual(websiteToursSettingViewModel.IsEnabled, viewModel.IsEnabled);
        }

        /// <summary>
        /// Scenario: Test the loads the edit website tour light box.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void LoadEditWebsiteTourLightBoxNullTest()
        {
            // Act
            var actual = _target.LoadEditWebsiteTourLightBox(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user click save button in website Tour light box
        /// Expectation: If website tour access then give success true in light box result
        /// </summary>
        [TestMethod]
        public void SaveWebsiteTourSuccessTest()
        {
            //Arrange
            var websiteToursSettingViewModel = new WebsiteToursSettingViewModel
            {
                Id = 1, Code = WebsiteTourCode.MainPage, StartDate = new DateTime(2018, 07, 12, 00, 00, 00), Category = WebsiteTourCategory.General, IsNewFeature = false, AutoTrigger = false,
                IsEnabled = true
            };
            MockWebsiteTourServiceProxy.Expect(x => x.Update(WebsiteTour)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.SaveWebsiteTour(websiteToursSettingViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user click save button in website Tour light box
        /// Expectation: If website tour not found then give error message in light box result
        /// </summary>
        [TestMethod]
        public void SaveWebsiteTourForNotFoundTest()
        {
            //Arrange
            var websiteToursSettingViewModel = new WebsiteToursSettingViewModel
            {
                Id = 1, Code = WebsiteTourCode.MainPage, StartDate = new DateTime(2018, 07, 12, 00, 00, 00), Category = WebsiteTourCategory.General, IsNewFeature = false,
                AutoTrigger = false, IsEnabled = true
            };
            MockWebsiteTourServiceProxy.Expect(x => x.Update(WebsiteTour)).Return(ResponseStatus.NotFound).IgnoreArguments();

            // Act
            var actual = _target.SaveWebsiteTour(websiteToursSettingViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var model = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.AreEqual(ResponseStatus.NotFound, model.Message);
        }

        /// <summary>
        /// Scenario: When user click save button in website tour light box
        /// Expectation: If website tour data is invalid  then give error message in light box result
        /// </summary>
        [TestMethod]
        public void SaveWebsiteTourInvalidDataTest()
        {
            // Act
            var actual = _target.SaveWebsiteTour(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var model = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.AreEqual(TextResources.InvalidData, model.Message);
        }

        #endregion

        #region Test Data        

        /// <summary>
        /// Gets the website tour list response.
        /// </summary>
        /// <value>
        /// The website tour list response.
        /// </value>
        private static WebsiteTourListResponse WebsiteTourListResponse
        {
            get
            {
                var websiteTourListResponse = new WebsiteTourListResponse();
                websiteTourListResponse.WebsiteTours.AddRange(WebsiteTours);
                return websiteTourListResponse;
            }
        }

        /// <summary>
        /// Gets the website tours.
        /// </summary>
        /// <value>
        /// The website tours.
        /// </value>
        private static List<WebsiteTour> WebsiteTours => new List<WebsiteTour>
        {
            new WebsiteTour
            {
                Id = 1, Code = WebsiteTourCode.MainPage, StartDate = new DateTime(2018, 07, 12, 00, 00, 00), Category = WebsiteTourCategory.General, Title = "Basis",
                IsNewFeature = false, AutoTrigger = false, IsEnabled = true, Description = "Een introductie van de basis functies."
            }
        };

        /// <summary>
        /// Gets the website tour.
        /// </summary>
        /// <value>
        /// The website tour.
        /// </value>
        private static WebsiteTour WebsiteTour => new WebsiteTour
        {
            Id = 1,
            Code = WebsiteTourCode.MainPage,
            StartDate = new DateTime(2018, 07, 12, 00, 00, 00),
            Category = WebsiteTourCategory.General,
            Title = "Basis",
            IsNewFeature = false,
            AutoTrigger = false,
            IsEnabled = true,
            Description = "Een introductie van de basis functies."
        };

        #endregion
    }
}
