using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Publisher;
using LI.Web.Areas.Administrator.Controllers.Company;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Core.Validators;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Publisher sso setting controller test class
    /// </summary>
    [TestClass]
    public class PublisherSsoSettingControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherSsoSettingController _target;

        /// <summary>
        /// The mock logging manager
        /// </summary>
        private ILoggingManager _mockLoggingManager;

        /// <summary>
        /// The mock publisher sso validator
        /// </summary>
        private IPublisherSsoValidator _mockPublisherSsoValidator;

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
            _mockLoggingManager = MockRepository.GenerateMock<ILoggingManager>();
            _mockPublisherSsoValidator = MockRepository.GenerateMock<IPublisherSsoValidator>();
            _target = new PublisherSsoSettingController
            {
                PublisherSsoServiceProxy = MockCompanyPublisherSsoServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy,
                SsoSamlManagementServiceProxy = MockSsoSamlManagementServiceProxy,
                LogManager = _mockLoggingManager,
                PublisherSsoValidator = _mockPublisherSsoValidator,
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
        /// Scenario: Test get company publisher sso details.
        /// Expectation: Returns company publisher sso details as expected response.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const string comapnyName = "Kluwer";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(0)).Return(comapnyName).IgnoreArguments();
            MockCompanyPublisherSsoServiceProxy.Expect(x => x.GetSso(0)).Return(new Collection<PublisherSsoResponse>
                    {
                        new PublisherSsoResponse { SessionRequestVariable = "xc",SsoId = 123,IsEnable = true,SessionRequestUrl = "cxc",IsEnableForCompany = true,IsShowMessage = true,IsVisibleSamlAddOption = true,Protocol =PublisherSsoRequestProtocol.HttpGet},
                        new PublisherSsoResponse { SessionRequestVariable = "x2c",SsoId = 542,IsEnable = false,SessionRequestUrl = "cxA",IsEnableForCompany = true,IsShowMessage = true,IsVisibleSamlAddOption = true,Protocol =PublisherSsoRequestProtocol.Saml},
                    }).IgnoreArguments();

            //Act
            var actual = _target.Index(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var viewModel = actual.Model as CompanyPublisherSsoResponseViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.IsNotNull(viewModel.CompanyName);
            Assert.AreEqual(comapnyName, viewModel.CompanyName);
            Assert.AreEqual(1, viewModel.CompanyId, "Invalid Company Id");
            Assert.AreEqual("cxc", viewModel.PublisherSsoResponses.First().SessionRequestUrl, "SessionRequestUrl is not equal");
            Assert.AreEqual(123, viewModel.PublisherSsoResponses.First().SsoId, "Invalid Sso Id");
            Assert.AreEqual(true, viewModel.PublisherSsoResponses.First().IsEnable, "IsEnable is not equal");
            Assert.AreEqual(PublisherSsoRequestProtocol.HttpGet, viewModel.PublisherSsoResponses.First().Protocol, "Protocol is not equal");
            Assert.AreEqual("cxA", viewModel.PublisherSsoResponses.Last().SessionRequestUrl, "SessionRequestUrl is not equal");
            Assert.AreEqual(542, viewModel.PublisherSsoResponses.Last().SsoId, "Invalid Sso Id");
            Assert.AreEqual(false, viewModel.PublisherSsoResponses.Last().IsEnable, "IsEnable is not equal");
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, viewModel.PublisherSsoResponses.Last().Protocol, "Protocol is not equal");
        }

        /// <summary>
        /// Scenario: Test get company publisher sso details with invalid data.
        /// Expectation: Returns response as bad request status code when invalid data entered by user
        /// </summary>
        [TestMethod]
        public void IndexWithInvalidDataTest()
        {
            //Act
            var actual = _target.Index(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test save company publisher sso.
        /// Expectation: Returns response as success when data inserted successfully in db.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            const string response = ResponseStatus.Success;
            var savePublisherSsoRequestViewModel = new SavePublisherSsoRequestViewModel
            {
                CompanyId = 1,
                SsoIdsToDelete = new Collection<long> { 1, 2, 3 },
                PublisherSsoDetails = new Collection<CompanyPublisherSsoViewModel>
                    {
                        new CompanyPublisherSsoViewModel { SessionRequestVariable = "xc",SsoId = 1},
                        new CompanyPublisherSsoViewModel { SessionRequestVariable = "x2c",SsoId = 2},
                    }
            };
            MockCompanyPublisherSsoServiceProxy.Expect(x => x.Save(null)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(1, savePublisherSsoRequestViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(response, actual.Data);
        }

        /// <summary>
        /// Scenario: Test save company publisher sso.
        /// Expectation: Returns response as invalid.
        /// </summary>
        [TestMethod]
        public void SaveInvalidModelTest()
        {
            //Arrange
            _target.ModelState.AddModelError("SessionRequestVariable", @"invalid session request variable");
            var savePublisherSsoRequestViewModel = new SavePublisherSsoRequestViewModel
            {
                CompanyId = 1,
                SsoIdsToDelete = new Collection<long> { 1, 2, 3 },
                PublisherSsoDetails = new Collection<CompanyPublisherSsoViewModel>
                    {
                        new CompanyPublisherSsoViewModel { SessionRequestVariable = "xc",SsoId = 1},
                        new CompanyPublisherSsoViewModel { SessionRequestVariable = "x2c",SsoId = 2},
                    }
            };

            //Act
            var actual = _target.Save(1, savePublisherSsoRequestViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual(TextResources.InvalidData, actual.Data);
        }

        /// <summary>
        /// Scenario: Test save company publisher sso details with invalid data.
        /// Expectation: Returns response as bad request status code when invalid data to save.
        /// </summary>
        [TestMethod]
        public void SaveWithNullTest()
        {
            //Act
            var actual = _target.Save(0, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test the sso saml details are successfully fetch or not.
        /// Expectation: Returns response as sso saml details.
        /// </summary>
        [TestMethod]
        public void LoadSamlParameterDetailTest()
        {
            //Arrange
            const int companyId = 0;
            const long ssoId = 0;
            MockSsoSamlManagementServiceProxy.Expect(x => x.GetSsoSaml(companyId, ssoId)).Return(new Collection<CompanySsoSamlData>
                    {
                        new CompanySsoSamlData { Id = 453,ParameterName = "companyssoid", ParameterValue = "{$companySSOID}"},
                        new CompanySsoSamlData { Id = 249,ParameterName = "literal", ParameterValue = "{This is a literal value}"},
                    }).IgnoreArguments();

            //Act
            var actual = _target.LoadSamlParameterDetail(1, 1) as PartialViewResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            var viewModel = actual.Model as ICollection<CompanySsoSamlDataViewModel>;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(453, viewModel.First().Id);
            Assert.AreEqual("companyssoid", viewModel.First().ParameterName);
            Assert.AreEqual("{$companySSOID}", viewModel.First().ParameterValue);
        }

        /// <summary>
        /// Scenario: Test the sso saml details are successfully fetch or not when invalid data given by user.
        /// Expectation: Returns response as sso saml details.
        /// </summary>
        [TestMethod]
        public void LoadSamlParameterDetailWithInvalidDataTest()
        {
            //Act
            var actual = _target.LoadSamlParameterDetail(0, 1) as HttpStatusCodeResult;

            //Assert 
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test the sso saml details are successfully saved in db or not.
        /// Expectation: Returns response as success if data saved in db successfully.
        /// </summary>
        [TestMethod]
        public void SaveSsoSamlDetailsTest()
        {
            //Arrange
            MockSsoSamlManagementServiceProxy.Expect(x => x.Save(null)).Return(ResponseStatus.Success).IgnoreArguments();
            var saveSsoSamlRequestViewModel = new SaveSsoSamlRequestViewModel
            {
                CompanyId = 552,
                Ids = new Collection<int> { 1, 3, 5 },
                SsoId = 24,
                SsoSamlDetails = new Collection<CompanySsoSamlDataViewModel>
                    {
                        new CompanySsoSamlDataViewModel { Id = 249,ParameterName = "id",ParameterValue = "{userid}"},
                        new CompanySsoSamlDataViewModel { Id = 485,ParameterName = "cvx",ParameterValue = "cv{v}"},
                    }
            };

            //Act
            var actual = _target.SaveSsoSamlDetails(1, saveSsoSamlRequestViewModel) as JsonResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual.Data);
        }

        /// <summary>
        /// Scenario: Test save sso saml details.
        /// Expectation: Returns response as invalid.
        /// </summary>
        [TestMethod]
        public void SaveSsoSamlDetailsInvalidModelTest()
        {
            //Arrange
            _target.ModelState.AddModelError("ParameterName", @"invalid parameter name");
            var saveSsoSamlRequestViewModel = new SaveSsoSamlRequestViewModel
            {
                CompanyId = 552,
                Ids = new Collection<int> { 1, 3, 5 },
                SsoId = 24,
                SsoSamlDetails = new Collection<CompanySsoSamlDataViewModel>
                    {
                        new CompanySsoSamlDataViewModel { Id = 249,ParameterName = "id",ParameterValue = "userid}"},
                        new CompanySsoSamlDataViewModel { Id = 485,ParameterName = "cvx",ParameterValue = "cv{v}"},
                    }
            };

            //Act
            var actual = _target.SaveSsoSamlDetails(1, saveSsoSamlRequestViewModel) as JsonResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.AreEqual(TextResources.InvalidData, actual.Data);
        }

        /// <summary>
        /// Scenario: Test the sso saml details with invalid data are successfully saved in db or not.
        /// Expectation: Returns response as bad request status code when invalid data to save.
        /// </summary>
        [TestMethod]
        public void SaveInvalidSsoSamlDetailsTest()
        {
            //Act
            var actual = _target.SaveSsoSamlDetails(0, null) as HttpStatusCodeResult;

            //Assert 
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test the default saml details are successfully fetch from db.
        /// Expectation: Returns response as saml details.
        /// </summary>
        [TestMethod]
        public void GetDefaultSsoSamlTest()
        {
            //Arrange
            const long ssoId = 0;
            MockSsoSamlManagementServiceProxy.Expect(x => x.GetSsoSamlBySsoId(ssoId)).Return(new Collection<SsoSamlData>
                {
                    new SsoSamlData {Id = 1,ParameterName = "username",ParameterValue = "{$dbfield.appuser.fullname}"},
                    new SsoSamlData {Id = 2,ParameterName = "useremail",ParameterValue = "{$dbfield.appuser.email}"},
                }).IgnoreArguments();

            //Act
            var actual = _target.GetDefaultSsoSaml(1) as JsonResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            var model = actual.Data as ICollection<SsoSamlData>;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(1, model.First().Id, "Id is not equal");
            Assert.AreEqual("username", model.First().ParameterName, "Saml Parameter Name is not equal");
            Assert.AreEqual("{$dbfield.appuser.fullname}", model.First().ParameterValue, "Saml Parameter Value is not equal");
            Assert.AreEqual(2, model.Count);
        }

        /// <summary>
        /// Scenario: Test the default saml details are successfully fetch from db when invalid input given by user.
        /// Expectation: Returns response as bad request status code.
        /// </summary>
        [TestMethod]
        public void GetDefaultSsoSamlInvalidTest()
        {
            //Act
            var actual = _target.GetDefaultSsoSaml(0) as HttpStatusCodeResult;

            //Assert 
            Assert.IsNotNull(actual, "result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test the given saml value is valid for save in db or not.
        /// Expectation: Returns response as true when saml value is valid.
        /// </summary>
        [TestMethod]
        public void ValidateSamlValueForPublisherSsoTest()
        {
            //Arrange
            const string samlParameterValue = "{{$dbfield.Company.Name}";
            _mockPublisherSsoValidator.Expect(x => x.IsValidSamlParameterValue(null)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.ValidateSamlValue(samlParameterValue) as JsonResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.IsNotNull(actual.Data, "isvalid should not be null");
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test the given saml value is valid for save in db.
        /// Expectation: Returns response as true if saml value is valid.
        /// </summary>
        [TestMethod]
        public void ValidateSamlValueTest()
        {
            //Arrange
            const string samlParameterValue = "{Company}";
            _mockPublisherSsoValidator.Expect(x => x.IsValidSamlParameterValue(null)).Return(true).IgnoreArguments();


            //Act
            var actual = _target.ValidateSamlValue(samlParameterValue) as JsonResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test the invalid saml parameter value given by user.
        /// Expectation: Returns response as false if saml value is invalid to save in db.
        /// </summary>
        [TestMethod]
        public void ValidateSamlValueWithInvalidValueTest()
        {
            //Arrange
            const string samlParameterValue = "Company}";
            _mockPublisherSsoValidator.Expect(x => x.IsValidSamlParameterValue(null)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.ValidateSamlValue(samlParameterValue) as JsonResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test the subscription details fetch with ssoid and companyid.
        /// Expectation: Returns subscriptions.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionDetailsTest()
        {
            //Arrange
            MockCompanyPublisherSsoServiceProxy.Expect(x => x.GetSubscriptionDetails(0, 0)).Return(new Collection<SsoSubscriptionDetails>
                {
                    new SsoSubscriptionDetails { Code = "PRD-10290741",DisplayCode = "Collectie Notariaat Ondernemingsrecht Basis",Name = "Collectie Notariaat Ondernemingsrecht Basis"},
                    new SsoSubscriptionDetails { Code = "PRD-10103829",DisplayCode = "Module Handhaving Leefomgeving",Name = "Module Handhaving Leefomgeving"},
                    new SsoSubscriptionDetails { Code = "PRD-10176951",DisplayCode = "RI",Name = "Rechtspraak Insolventierecht"},
                }).IgnoreArguments();

            //Act
            var actual = _target.GetSubscriptionDetails(1, 1) as PartialViewResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            var model = actual.Model as SsoSubscriptionViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual("PRD-10290741", model.SsoSubscriptionDetails.First().Code, "Code is not equal");
            Assert.AreEqual("Collectie Notariaat Ondernemingsrecht Basis", model.SsoSubscriptionDetails.First().DisplayCode, "DisplayCode is not equal");
            Assert.AreEqual("Collectie Notariaat Ondernemingsrecht Basis", model.SsoSubscriptionDetails.First().Name, "Name is not equal");
            Assert.AreEqual("PRD-10176951", model.SsoSubscriptionDetails.Last().Code, "Code is not equal");
            Assert.AreEqual("RI", model.SsoSubscriptionDetails.Last().DisplayCode, "DisplayCode is not equal");
            Assert.AreEqual("RI-Rechtspraak Insolventierecht", model.SsoSubscriptionDetails.Last().Name, "Name is not equal");
        }

        /// <summary>
        /// Scenario: Test the subscription details fetch when exception occurs.
        /// Expectation: Returns error message when exception occurs.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionDetailsWhenExceptionTest()
        {
            //Arrange
            MockCompanyPublisherSsoServiceProxy.Expect(x => x.GetSubscriptionDetails(0, 0)).Throw(new HttpException("test")).IgnoreArguments();

            //Act
            var actual = _target.GetSubscriptionDetails(0, 0) as PartialViewResult;

            //Assert 
            Assert.IsNotNull(actual, "Result data should not be null");
            var model = actual.Model as SsoSubscriptionViewModel;
            Assert.IsNotNull(model);
            Assert.IsTrue(TextResources.AdministratorCompanyPublisherSsoSubscriptionErrorMessage.IndexOf("Error while invoking service", StringComparison.Ordinal) > -1);
        }

        #endregion

    }
}
