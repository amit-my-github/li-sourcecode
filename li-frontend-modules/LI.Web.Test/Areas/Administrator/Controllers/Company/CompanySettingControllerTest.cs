using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Web.Areas.Administrator.Controllers.Company;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Test class for company setting controller
    /// </summary>
    [TestClass]
    public class CompanySettingControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private CompanySettingController _target;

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
            _target = new CompanySettingController
            {
                CompanySettingManagementService = MockCompanySettingServiceProxy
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
        /// Scenario: Test index action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.GetCompanySettings(2)).Return(CompanySettingData).IgnoreArguments();
            
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test index getcompanyinfo action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyInfoTest()
        {
            // Arrange
            var response = CompanySettingData;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.GetCompanySettings(2)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test updatecompanysetting action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UpdateCompanySettingsTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.UpdateCompanySettings(CompanySettingData)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(CompanySettingViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test updatecompanysetting action 
        /// Expectation: Result should be not found.
        /// </summary>
        [TestMethod]
        public void UpdateCompanySettingsNotFoundTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.UpdateCompanySettings(CompanySettingData)).Return(ResponseStatus.NotFound).IgnoreArguments();

            //Act
            var actual = _target.Save(CompanySettingViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test updatecompanysetting action 
        /// Expectation: Result should be model error.
        /// </summary>
        [TestMethod]
        public void UpdateCompanySettingsModelErrorTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.UpdateCompanySettings(CompanySettingData)).Return(ResponseStatus.NotFound).IgnoreArguments();

            //Act
            var actual = _target.Save(CompanySettingViewModelInvalid) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test updatecompanysetting action 
        /// Expectation: Result should be model not valid error.
        /// </summary>
        [TestMethod]
        public void UpdateCompanySettingsInvalidModelTest()
        {
            // Arrange
            _target.ModelState.AddModelError("Place", @"Place is required");
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.UpdateCompanySettings(CompanySettingData)).Return(ResponseStatus.NotFound).IgnoreArguments();

            //Act
            var actual = _target.Save(CompanySettingViewModelInvalid) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test updatecompanysetting action 
        /// Expectation: Result should be duplicate.
        /// </summary>
        [TestMethod]
        public void UpdateCompanySettingsDuplicateTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.UpdateCompanySettings(CompanySettingData)).Return(ResponseStatus.Duplicate).IgnoreArguments();

            //Act
            var actual = _target.Save(CompanySettingViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test update companylogo action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UpdateCompanyLogoTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.UpdateCompanySettings(CompanySettingData)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(CompanySettingViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test update invalid companylogo action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UpdateCompanyInvalidLogoTest()
        {
            //Act
            var actual = _target.Save(CompanySettingViewModelInvalidFile) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test delete companylogo action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteCompanyLogoTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;

            MockCompanySettingServiceProxy.Expect(x => x.DeleteCompanyLogo(2, 1)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.DeleteCompanyLogo(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test delete companylogo action 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteCompanyLogoBadRequestTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;

            MockCompanySettingServiceProxy.Expect(x => x.DeleteCompanyLogo(2, 1)).Return(ResponseStatus.Invalid).IgnoreArguments();

            //Act
            var actual = _target.DeleteCompanyLogo(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test updatecompanysetting action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UpdateCompanySiteAccessTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.UpdateCompanySettings(CompanySettingData)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(CompanySettingViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }


        /// <summary>
        /// Scenario: Test to get Logo Image
        /// Expectation: Excpected result should be Image File.
        /// </summary>
        [TestMethod]
        public void GetLogoImageTest()
        {
            //Arrange
            var expectedResult = LogoData;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCompanySettingServiceProxy.Expect(x => x.GetLogo(1, 2)).Return(expectedResult).IgnoreArguments();

            //Act
            var actualResult = _target.GetLogoImage(1) as FileContentResult;

            //Assert
            Assert.IsNotNull(actualResult, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test to preview color selection when all colors passed
        /// Expectation: Method should return primary color, secondary color and secondary fore color in view as passed
        /// </summary>
        [TestMethod]
        public void PreviewColorSelectionTest()
        {
            //Arrange
            const string expectedPrimaryColor = "#cc0000";
            const string expectedSecondaryColor = "#cc0000";
            const string expectedSecondaryForeColor = "#000000";
            var previewColorSelectionViewModel = new PreviewColorSelectionViewModel { PrimaryColor = expectedPrimaryColor, SecondaryColor = expectedSecondaryColor, SecondaryForeColor = expectedSecondaryForeColor, SubSiteId = 1 };

            // Act
            var actual = _target.PreviewColorSelection(previewColorSelectionViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PreviewColorSelectionViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(expectedPrimaryColor, viewModel.PrimaryColor, "PrimaryColor is not equal");
            Assert.AreEqual(expectedSecondaryColor, viewModel.SecondaryColor, "SecondaryColor is not equal");
            Assert.AreEqual(expectedSecondaryForeColor, viewModel.SecondaryForeColor, "SecondaryForeColor is not equal");
        }

        /// <summary>
        /// Scenario: Test to preview color selection when no color passed
        /// Expectation: Method should return default colors for subsite
        /// </summary>
        [TestMethod]
        public void PreviewColorSelectionWithDefaultColorTest()
        {
            //Arrange
            const string expectedPrimaryColor = ThemeColor.LegalIntelligencePrimary;
            const string expectedSecondaryColor = ThemeColor.LegalIntelligenceSecondary;
            const string expectedSecondaryForeColor = ThemeColor.LegalIntelligenceSecondaryForeColor;
            var previewColorSelectionViewModel = new PreviewColorSelectionViewModel { SubSiteId = 1 };

            // Act
            var actual = _target.PreviewColorSelection(previewColorSelectionViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PreviewColorSelectionViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(expectedPrimaryColor, viewModel.PrimaryColor, "PrimaryColor is not equal");
            Assert.AreEqual(expectedSecondaryColor, viewModel.SecondaryColor, "SecondaryColor is not equal");
            Assert.AreEqual(expectedSecondaryForeColor, viewModel.SecondaryForeColor, "SecondaryForeColor is not equal");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the company data response.
        /// </summary>
        /// <value>
        /// The company respose data.
        /// </value>
        public static CompanySettingData CompanySettingData
        {
            get
            {
                var companySettingData = new CompanySettingData
                {
                    Id = 1,
                    Name = "new company",
                    ContactPersonName = "sdfs",
                    Address = "sdf",
                    Postcode = "sdf",
                    City = "sdf",
                    PhoneNumber = "sdf",
                    IsHelpdesk = null,
                    HelpdeskEmail = "sdf",
                    FeedbackText = "sdf",
                    ContactPersonEmailAddress = "sdf",
                    CompanySettingSiteConfiguration = CompanySettingSiteConfiguration

                };
                return companySettingData;
            }
        }

        /// <summary>
        /// Gets the company setting site configuration list response.
        /// </summary>
        /// <value>
        /// The company setting site configuration list.
        /// </value>
        public static List<CompanySettingSiteConfigurationViewModel> CompanySettingSiteConfigurationViewModel
        {
            get
            {
                var companySettingDatas = new List<CompanySettingSiteConfigurationViewModel>();
                {

                    var companySettingData = new CompanySettingSiteConfigurationViewModel
                    {
                        ThemeColor = "#023113",
                        SubSiteId = 1,
                        SubSiteName = "LI",
                        IsLogoExists = true,
                        File = GetFile()
                    };
                    companySettingDatas.Add(companySettingData);

                    companySettingData = new CompanySettingSiteConfigurationViewModel
                    {
                        ThemeColor = "#023213",
                        SubSiteId = 2,
                        SubSiteName = "PI",
                        IsLogoExists = true,
                        File = GetFile()

                    };
                    companySettingDatas.Add(companySettingData);
                }
                return companySettingDatas;
            }
        }


        /// <summary>
        /// Gets the company setting view model response.
        /// </summary>
        /// <value>
        /// The company setting view model data.
        /// </value>
        public static CompanySettingViewModel CompanySettingViewModel
        {

            get
            {
                var companySettingViewModel = new CompanySettingViewModel
                {
                    Name = "new name",
                    ContactPersonName = "sdfs",
                    Address = "test",
                    Postcode = "sdf",
                    Place = "",
                    PhoneNumber = "4343435555",
                    EmailAddress = "test@test.com",
                    HelpdeskAvailable = true,
                    HelpdeskEmail = "Email@email.com",
                    CompanySettingTextOnFeedbackPage = "Test",
                    CompanySettingSiteConfigurationViewModel = CompanySettingSiteConfigurationViewModel

                };
                return companySettingViewModel;

            }
        }

        /// <summary>
        /// Gets the company setting site configuration invalid view model.
        /// </summary>
        /// <value>
        /// The company setting site configuration invalid view model.
        /// </value>
        public static List<CompanySettingSiteConfigurationViewModel> CompanySettingSiteConfigurationInvalidViewModel
        {
            get
            {
                var companySettingDatas = new List<CompanySettingSiteConfigurationViewModel>();
                {

                    var companySettingData = new CompanySettingSiteConfigurationViewModel
                    {
                        ThemeColor = "#023113",
                        SubSiteId = 1,
                        SubSiteName = "LI",
                        IsLogoExists = true,
                        File = GetInvalidFile()
                    };
                    companySettingDatas.Add(companySettingData);

                    companySettingData = new CompanySettingSiteConfigurationViewModel
                    {
                        ThemeColor = "#023213",
                        SubSiteId = 2,
                        SubSiteName = "PI",
                        IsLogoExists = true,
                        File = GetInvalidFile()

                    };
                    companySettingDatas.Add(companySettingData);
                }
                return companySettingDatas;
            }
        }

        /// <summary>
        /// Gets the company setting view model invalid file.
        /// </summary>
        /// <value>
        /// The company setting view model invalid file.
        /// </value>
        public static CompanySettingViewModel CompanySettingViewModelInvalidFile
        {

            get
            {
                var companySettingViewModel = new CompanySettingViewModel
                {
                    Name = "new name",
                    ContactPersonName = "sdfs",
                    Address = "test",
                    Postcode = "sdf",
                    Place = "",
                    PhoneNumber = "4343435555",
                    EmailAddress = "test@test.com",
                    HelpdeskAvailable = true,
                    HelpdeskEmail = "Email@email.com",
                    CompanySettingTextOnFeedbackPage = "Test",
                    CompanySettingSiteConfigurationViewModel = CompanySettingSiteConfigurationInvalidViewModel

                };
                return companySettingViewModel;

            }
        }

        /// <summary>
        /// Gets the company setting view model invalid response.
        /// </summary>
        /// <value>
        /// The company setting view model data.
        /// </value>
        public static CompanySettingViewModel CompanySettingViewModelInvalid
        {

            get
            {
                var companySettingViewModel = new CompanySettingViewModel
                {
                    Name = "new name",
                    ContactPersonName = "sdfs",
                    Address = "test",
                    Postcode = "sdf",
                    Place = "",
                    PhoneNumber = "4343435555",
                    EmailAddress = "test@test.com",
                    HelpdeskAvailable = true,
                    HelpdeskEmail = "",
                    CompanySettingTextOnFeedbackPage = "",
                    CompanySettingSiteConfigurationViewModel = CompanySettingSiteConfigurationViewModel,

                };
                return companySettingViewModel;

            }
        }

        /// <summary>
        /// Gets the http postbase file.
        /// </summary>
        /// <value>
        /// The http postbase file.
        /// </value>
        private static HttpPostedFileBase GetFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("file1.png");
            file1Mock.Stub(x => x.ContentLength).Return(110888);
            file1Mock.Stub(x => x.ContentType).Return("image/png");
            file1Mock.Stub(x => x.InputStream.Length).Return(110888);
            return file1Mock;
        }

        /// <summary>
        /// Gets the invalid file.
        /// </summary>
        /// <returns></returns>
        private static HttpPostedFileBase GetInvalidFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("file1.xls");
            file1Mock.Stub(x => x.ContentLength).Return(110888);
            file1Mock.Stub(x => x.ContentType).Return("image/xls");
            file1Mock.Stub(x => x.InputStream.Length).Return(110888);
            return file1Mock;
        }

        /// <summary>
        /// Gets the logo data.
        /// </summary>
        /// <value>
        /// The logo data.
        /// </value>
        public static Logo LogoData
        {
            get
            {
                var logoData = new Logo
                {
                    LogoImage = new byte[] { 100, 32, 31, 24 },
                    LogoImageContentType = ".jpg"

                };
                return logoData;
            }
        }

        /// <summary>
        /// Gets the company setting site configuration list response.
        /// </summary>
        /// <value>
        /// The company setting site configuration list.
        /// </value>
        public static ICollection<CompanySettingSiteConfiguration> CompanySettingSiteConfiguration
        {

            get
            {
                var companySettingDatas = new List<CompanySettingSiteConfiguration>();
                {

                    var companySettingData = new CompanySettingSiteConfiguration
                        {
                            SubSiteId = 1,
                            SubSiteName = "LI",
                            Logo = LogoData
                        };
                    companySettingDatas.Add(companySettingData);

                    companySettingData = new CompanySettingSiteConfiguration
                    {
                        SubSiteId = 1,
                        SubSiteName = "PI",
                        Logo = LogoData
                    };
                    companySettingDatas.Add(companySettingData);
                }
                return companySettingDatas;

            }
        }
        
        #endregion

    }
}
