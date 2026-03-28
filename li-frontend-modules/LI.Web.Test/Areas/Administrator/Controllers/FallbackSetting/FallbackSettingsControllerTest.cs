using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Web.Areas.Administrator.Controllers.Settings;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.FallbackSetting
{
    /// <summary>
    /// Fallback settings controller test class
    /// </summary>
    [TestClass]
    public class FallbackSettingsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private FallbackSettingsController _target;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run..
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new FallbackSettingsController
            {
                PublisherService = MockPublishersServiceProxy,
                FallbackSettingService = MockFallbackSettingServiceProxy,
                SourceService = MockSourceServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy

            };
            InitializeController(_target);
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: test get fallback setting list.
        /// Expectation: returns fallback setting list as expected response.
        /// </summary>
        [TestMethod]
        public void GetFallbackSettingListTest()
        {
            //Arrange
            var fallbackSettingList = FallbackSettings;
            MockFallbackSettingServiceProxy.Expect(x => x.GetDocumentFallbacks()).Return(fallbackSettingList);

            //Act
            var actual = _target.GetFallbackSettings() as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var jsonToken = actual.Parse();
            var fallback = jsonToken.GetObject<ICollection<FallbackSettingDetailViewModel>>("response");
            Assert.IsNotNull(fallback, "fallback setting should not be null");
            Assert.AreEqual(FallbackSettings.Count, fallback.Count);
        }

        /// <summary>
        /// Scenario: test get publishers.
        /// Expectation: returns publishers as expected response.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockPublishersServiceProxy.Expect(x => x.GetPublishersFromSolr()).Return(PublisherDetails);
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies()).Return(CompanyDataList);

            //Act
            var actual = _target.Index();

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.IsNotNull(FallbackSettingViewModel, "Result data should not be null");
        }

        /// <summary>
        /// Scenario: test with no publishers on response.
        /// Expectation: returns publishers as expected response.
        /// </summary>
        [TestMethod]
        public void IndexWithNoPublishersTest()
        {
            //Arrange
            MockPublishersServiceProxy.Expect(x => x.GetPublishersFromSolr()).Return(new List<string>());
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies()).Return(CompanyDataList);

            //Act
            var actual = _target.Index();

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.IsNotNull(FallbackSettingViewModel, "Result data should not be null");
        }

        /// <summary>
        /// Scenario: test get sources for selected publisher with publisher.
        /// Expectation: returns sources as expected response.
        /// </summary>
        [TestMethod]
        public void GetSourcesByPublisherTest()
        {
            //Arrange
            MockSourceServiceProxy.Expect(x => x.GetSourcesFromSolr("Kluwer")).Return(SourceData);

            //Act
            var actual = _target.GetSourcesByPublisher("Kluwer");

            //Assert
            Assert.IsNotNull(actual, "fallback setting should not be null");
        }

        /// <summary>
        /// Scenario: test get sources for selected publisher when publisher is empty.
        /// Expectation: returns default value for source.
        /// </summary>
        [TestMethod]
        public void GetSourcesByInvalidPublisherTest()
        {
            //Act
            var actual = _target.GetSourcesByPublisher(string.Empty);

            //Assert
            Assert.IsNotNull(actual, "fallback setting should not be null");
        }

        /// <summary>
        /// Scenario:  test delete action method for selected fallback.
        /// Expectation: returns fallback setting list as expected response.
        /// </summary>
        [TestMethod]
        public void DeleteFallbackSettingDetailTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockFallbackSettingServiceProxy.Expect(x => x.RemoveDocumentFallback(1, 1)).Return(ResponseStatus.Success);

            //Act
            var actual = _target.RemoveFallbackSettings(1) as JsonResult;

            //Assert
            var jsonToken = actual.Parse();
            var fallback = jsonToken.GetObject<string>("status");
            Assert.AreEqual(ResponseStatus.Success, fallback);
        }

        /// <summary>
        /// Scenario:  test delete action method for selected fallback with invalid status.
        /// Expectation: returns fallback setting list as expected response.
        /// </summary>
        [TestMethod]
        public void DeleteFallbackSettingDetailWithInvalidStatusTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockFallbackSettingServiceProxy.Expect(x => x.RemoveDocumentFallback(1, 1)).Return(ResponseStatus.Invalid);

            //Act
            var actual = _target.RemoveFallbackSettings(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: test delete action method for selected fallback when fallback id has invalid value.
        /// Expectation: returns as response status as bad request.
        /// </summary>
        [TestMethod]
        public void DeleteFallbackSettingDetailWithInvalidFallbackIdTest()
        {
            //Arrange
            MockFallbackSettingServiceProxy.Expect(x => x.RemoveDocumentFallback(0, 0));

            //Act
            var actual = _target.RemoveFallbackSettings(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: test save action method with fallback setting detail.
        /// Expectation: return success status code in response.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            MockFallbackSettingServiceProxy.Expect(x => x.Save(FallbackSetting)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(SaveFallbackSettingViewModel) as JsonResult;

            //Assert
            var jsonToken = actual.Parse();
            var fallback = jsonToken.GetObject<string>("response");
            Assert.AreEqual(ResponseStatus.Success, fallback);
        }

        /// <summary>
        /// Scenario: test save action method when fallback setting has no data entered.
        /// Expectation: returns as response status as bad request.
        /// </summary>
        [TestMethod]
        public void SaveNullTest()
        {
            //Arrange
            MockFallbackSettingServiceProxy.Expect(x => x.Save(null));

            //Act
            var actual = _target.Save(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: test save action method when source id value is invalid.
        /// Expectation: return success as status and save null value for source id in db.
        /// </summary>
        [TestMethod]
        public void SaveWhenSourceIdNullTest()
        {
            //Arrange
            MockFallbackSettingServiceProxy.Expect(x => x.Save(FallbackSetting)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var saveFallback = SaveFallbackSettingViewModel;
            saveFallback.Source = "Compare Flex BV";
            var actual = _target.Save(saveFallback) as JsonResult;

            //Assert
            var jsonToken = actual.Parse();
            var fallback = jsonToken.GetObject<string>("response");
            Assert.AreEqual(ResponseStatus.Success, fallback);
        }

        /// <summary>
        /// Scenario: Test save action method when invalid presentation type.
        /// Expectation: Return InvalidPresentationType status code in response.
        /// </summary>
        [TestMethod]
        public void SaveWhenInvalidPresentationTypeTest()
        {
            //Arrange
            var saveFallbackSettingViewModel = new SaveFallbackSettingViewModel
            {
                Publisher = "Diversen",
                Source = "AFM",
                PresentationType = PresentationType.LawBrowser
            };

            //Act
            var actual = _target.Save(saveFallbackSettingViewModel) as JsonResult;

            //Assert
            var jsonToken = actual.Parse();
            var response = jsonToken.GetObject<string>("response");
            Assert.AreEqual(ResponseStatus.InvalidPresentationType, response);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets or sets the source datas.
        /// </summary>
        /// <value>
        /// The source datas.
        /// </value>
        public static ICollection<string> SourceData => new List<string>
        {
            "Compare Flex BV", "Algemene voorwaarden"
        };

        /// <summary>
        /// Gets the fallback setting view model.
        /// </summary>
        /// <value>
        /// The fallback setting view model.
        /// </value>
        public static SaveFallbackSettingViewModel SaveFallbackSettingViewModel
        {
            get
            {
                var fallback = new SaveFallbackSettingViewModel
                {
                    Publisher = "Ars Aequi",
                    Source = "Compare Flex BV",
                    PresentationType = PresentationType.LocalContentPresentation
                };
                return fallback;
            }
        }

        /// <summary>
        /// Gets the fallback setting view model.
        /// </summary>
        /// <value>
        /// The fallback setting view model.
        /// </value>
        public static FallbackSettingViewModel FallbackSettingViewModel
        {
            get
            {
                var publisherList = new List<PublisherViewModel>
                {
                    new PublisherViewModel
                    {
                        Value = "Kluwer",
                        Name = "Kluwer"
                    }
                };
                var fallbackDetails = new FallbackSettingViewModel
                {
                    Publisher = "Kluwer",
                    Publishers = publisherList,
                    PresentationTypes = PresentationTypes
                };
                return fallbackDetails;
            }
        }

        /// <summary>
        /// Gets the fallback settings.
        /// </summary>
        /// <value>
        /// The fallback settings.
        /// </value>
        public static ICollection<LI.Model.BusinessModel.Documents.FallbackSetting> FallbackSettings
        {
            get
            {
                var fallbackSettings = new List<LI.Model.BusinessModel.Documents.FallbackSetting>();
                var fallbackSetting = new LI.Model.BusinessModel.Documents.FallbackSetting
                {
                    Id = 158,
                    Publisher = "Ars Aequi",
                    Source = "BlankAccessCode"
                };
                fallbackSettings.Add(fallbackSetting);
                var fallbackSetting1 = new LI.Model.BusinessModel.Documents.FallbackSetting
                {
                    Id = 160,
                    Publisher = "Baltzer Science Publishers",
                    Source = "PRICO-Privacy & Compliance"
                };
                fallbackSettings.Add(fallbackSetting1);
                return fallbackSettings;
            }
        }

        /// <summary>
        /// Gets the fallback setting.
        /// </summary>
        /// <value>
        /// The fallback setting.
        /// </value>
        public static LI.Model.BusinessModel.Documents.FallbackSetting FallbackSetting
        {
            get
            {
                var fallbackSetting = new LI.Model.BusinessModel.Documents.FallbackSetting
                {
                    Id = 158,
                    Publisher = "Ars Aequi",
                    Source = "BlankAccessCode"
                };
                return fallbackSetting;
            }
        }

        /// <summary>
        /// Gets the publisher details.
        /// </summary>
        /// <value>
        /// The publisher details.
        /// </value>
        public static ICollection<string> PublisherDetails => new List<string> { "Ars Aequi", "Baltzer Science Publishers" };


        /// <summary>
        /// Gets the types of the presentation.
        /// </summary>
        /// <value>
        /// The types of the presentation.
        /// </value>
        private static ICollection<SelectListItem> PresentationTypes => new List<SelectListItem>
        {
            new SelectListItem {Text = TextResources.Source, Value = PresentationType.Original},
            new SelectListItem {Text = TextResources.Source, Value = PresentationType.LocalContentPresentation},
            new SelectListItem {Text = TextResources.AdminFallbackSettingPresentationTypeLawBrowser, Value = PresentationType.LawBrowser}
        };

        /// <summary>
        /// Gets the company data list.
        /// </summary>
        /// <value>
        /// The company data list.
        /// </value>
        private static List<CompanyData> CompanyDataList
        {
            get
            {
                return new List<CompanyData>
                {
                    new CompanyData { CompanyId = 1, CompanyName = "test company" },
                    new CompanyData { CompanyId = 2, CompanyName = "test company 2" }
                };
            }
        }

        #endregion
    }
}
