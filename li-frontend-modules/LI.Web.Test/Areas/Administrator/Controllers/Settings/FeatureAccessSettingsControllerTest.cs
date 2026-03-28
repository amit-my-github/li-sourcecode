using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.Controllers.Settings;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Settings
{
    /// <summary>
    /// Feature access settings controller class
    /// </summary>
    [TestClass]
    public class FeatureAccessSettingsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private FeatureAccessSettingsController _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new FeatureAccessSettingsController
            {
                FeaturesSettingService = MockFeaturesSettingServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy,
                UserManagementServiceProxy = MockUserManagementServiceProxy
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
        /// Scenario: Test Index action for li-admin features list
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
        /// Scenario: Test the list of features when user load list page
        /// Expectation: features list should not be null.
        /// </summary>
        [TestMethod]
        public void GetFeaturesNotNullTest()
        {
            //Arrange
            MockFeaturesSettingServiceProxy.Expect(x => x.GetFeatures()).Return(FeaturesAccessResponse).IgnoreArguments();

            //Act
            var actual = _target.GetFeatures() as JsonResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var featuresList = jsonToken.GetObject<ICollection<FeatureData>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(FeaturesAccessResponse.Count, featuresList.Count);
        }

        /// <summary>
        /// Scenario: Test the list of features when user load list page
        /// Expectation: Features list should be null.
        /// </summary>
        [TestMethod]
        public void GetFeatureListNullTest()
        {
            //Arrange
            MockFeaturesSettingServiceProxy.Expect(x => x.GetFeatures()).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetFeatures() as JsonResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var listResponse = jsonToken.GetObject<List<FeatureData>>("response");
            Assert.IsNull(listResponse);
        }

        /// <summary>
        /// Scenario: Test load edit feature access action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadEditFeatureAccessLightBoxTest()
        {
            //Arrange
            var featureAccessSettingViewModel = new FeatureAccessSettingViewModel { Id = 1, Code = "F1", Enabled = true, Name = "Feature 1", Remarks = "This is feature 1" };

            // Act
            var actual = _target.LoadEditFeatureAccessLightBox(featureAccessSettingViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as FeatureAccessSettingViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(featureAccessSettingViewModel.Id, viewModel.Id);
            Assert.AreEqual(featureAccessSettingViewModel.Name, viewModel.Name);
            Assert.AreEqual(featureAccessSettingViewModel.Code, viewModel.Code);
            Assert.AreEqual(featureAccessSettingViewModel.Remarks, viewModel.Remarks);
            Assert.AreEqual(featureAccessSettingViewModel.Enabled, viewModel.Enabled);
        }

        /// <summary>
        /// Scenario: Test load edit feature access action
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void LoadEditFeatureAccessLightBoxBadRequestTest()
        {
            // Act
            var actual = _target.LoadEditFeatureAccessLightBox(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user click in save button after edit the feature access
        /// Expectation: Result should not be null and redirect to "~/Administrator/FeatureAccessSettings"
        /// </summary>
        [TestMethod]
        public void SaveFeatureAccessSuccessTest()
        {
            //Arrange
            var featureAccessSettingsContent = new FeatureAccessSettingData { Id = 1, FeatureCode = "F1", Feature = "Feature 1", IsEnabled = true, Remarks = "Test update", ModifiedBy = 1, ModifiedOn = DateTime.Now };
            var featureAccessSettingViewModel = new FeatureAccessSettingViewModel { Id = 1, Code = "F1", Name = "Feature 1", Enabled = true, Remarks = "Test update" };
            MockFeaturesSettingServiceProxy.Expect(x => x.SaveFeatureAccess(featureAccessSettingsContent)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.SaveFeatureAccess(featureAccessSettingViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/Administrator/FeatureAccessSettings", actual.Url);
        }

        /// <summary>
        /// Scenario: Test the Save feature access with bad request
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void SaveFeatureAccessBadRequestTest()
        {
            // Act
            var actual = _target.SaveFeatureAccess(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test to get the list of companies accessing the given feature with valid feature id
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetCompaniesByFeatureIdNotNullTest()
        {
            //Arrange
            const long featureId = 1;
            MockFeaturesSettingServiceProxy.Expect(x => x.GetCompaniesByFeatureId(featureId)).Return(FeatureAccessCompanyResponse).IgnoreArguments();

            // Act
            var actual = _target.GetCompaniesByFeatureId(featureId);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var companies = jsonToken.GetObject<ICollection<FeatureCompanyAccess>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(FeatureAccessCompanyResponse.Count, companies.Count);
            Assert.AreEqual(FeatureAccessCompanyResponse.ElementAt(0).CompanyId, companies.ElementAt(0).CompanyId);
            Assert.AreEqual(FeatureAccessCompanyResponse.ElementAt(0).CompanyName, companies.ElementAt(0).CompanyName);
        }

        /// <summary>
        /// Scenario: Test to get the list of companies accessing the given feature with not valid feature id or no companies accessing the given feature
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetCompaniesByFeatureIdNullTest()
        {
            //Arrange
            const long featureId = 55;
            MockFeaturesSettingServiceProxy.Expect(x => x.GetCompaniesByFeatureId(featureId)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetCompaniesByFeatureId(featureId);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test to get the list of users accessing the given feature with valid feature id
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetUsersByFeatureIdNotNullTest()
        {
            //Arrange
            const long featureId = 1;
            MockFeaturesSettingServiceProxy.Expect(x => x.GetUsersByFeatureId(featureId)).Return(FeatureAccessUserResponse).IgnoreArguments();

            // Act
            var actual = _target.GetUsersByFeatureId(featureId);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var users = jsonToken.GetObject<ICollection<FeatureUserAccess>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(FeatureAccessUserResponse.Count, users.Count);
            Assert.AreEqual(FeatureAccessUserResponse.ElementAt(0).CompanyId, users.ElementAt(0).CompanyId);
            Assert.AreEqual(FeatureAccessUserResponse.ElementAt(0).CompanyName, users.ElementAt(0).CompanyName);
            Assert.AreEqual(FeatureAccessUserResponse.ElementAt(0).UserId, users.ElementAt(0).UserId);
            Assert.AreEqual(FeatureAccessUserResponse.ElementAt(0).UserName, users.ElementAt(0).UserName);
        }

        /// <summary>
        /// Scenario: Test to get the list of users accessing the given feature with not valid feature id or no users accessing the given feature
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetUsersByFeatureIdZeroTest()
        {
            //Arrange
            const long featureId = 0;

            // Act
            var actual = _target.GetUsersByFeatureId(featureId);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test to get the list of roles accessing the given feature with valid feature id
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetRolesByFeatureIdNotNullTest()
        {
            //Arrange
            const long featureId = 1;
            MockFeaturesSettingServiceProxy.Expect(x => x.GetRolesByFeatureId(featureId)).Return(FeatureAccessRolesResponse).IgnoreArguments();

            // Act
            var actual = _target.GetRolesByFeatureId(featureId);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var roles = jsonToken.GetObject<ICollection<FeatureRoleAccess>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(FeatureAccessRolesResponse.Count, roles.Count);
            Assert.AreEqual(FeatureAccessRolesResponse.ElementAt(0).CompanyId, roles.ElementAt(0).CompanyId);
            Assert.AreEqual(FeatureAccessRolesResponse.ElementAt(0).CompanyName, roles.ElementAt(0).CompanyName);
        }

        /// <summary>
        /// Scenario: Test to get the list of roles accessing the given feature with not valid feature id or no roles accessing the given feature
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetRolesByFeatureIdNullTest()
        {
            //Arrange
            const long featureId = 75;
            MockFeaturesSettingServiceProxy.Expect(x => x.GetRolesByFeatureId(featureId)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetRolesByFeatureId(0);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user wants to delete the feature access right (for company,user or role) with valid feature access id
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessSuccessTest()
        {
            //Arrange
            const long featureId = 1;
            const string type = FeatureAccessWidget.Company;
            MockFeaturesSettingServiceProxy.Expect(x => x.DeleteFeatureAccess(featureId, type)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.DeleteFeatureAccess(featureId, type) as JsonResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user wants to delete the feature access right (for company,user or role) with not a valid feature access id or type
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessBadRequestTest()
        {
            //Arrange
            const long featureId = 1;
            const string type = FeatureAccessWidget.Company;

            // Act
            var actual = _target.DeleteFeatureAccess(featureId, type) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to delete the feature access right (for company,user or role) with not a valid feature access id or type 
        /// then light box will open
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadDeleteFeatureAccessLightBoxSuccessTest()
        {
            //Arrange
            var featureAccessDeleteViewModel = new FeatureAccessDeleteViewModel { Id = 1, DeleteType = "1", Name = "Feature 1" };

            // Act
            var actual = _target.LoadFeatureAccessDeleteLightBox(featureAccessDeleteViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as FeatureAccessDeleteViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(1, viewModel.Id);
            Assert.AreEqual("Feature 1", viewModel.Name);
            Assert.AreEqual("1", viewModel.DeleteType);
        }

        /// <summary>
        /// Scenario: When user wants to delete the feature access right (for company,user or role) with not a valid data
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void LoadDeleteFeatureAccessLightBoxBadRequestTest()
        {
            // Act
            var actual = _target.LoadFeatureAccessDeleteLightBox(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to save the feature access role access with valid data
        /// Expectation: Result should be not null and light box will be open
        /// </summary>
        [TestMethod]
        public void LoadSaveFeatureRoleAccessLightBoxSuccessTest()
        {
            //Arrange
            var featureRoleAccessViewModel = new FeatureRoleAccessViewModel { CompanyId = 1, FeatureId = 1, FeatureName = "Feature 1", Role = "" };
            MockCompanyManagementServiceProxy.Expect(x => x.GetActiveCompaniesForFeatureRoleAccess()).Return(Companies).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetAllRoles()).Return(SecurityRoles);

            // Act
            var actual = _target.LoadAddFeatureRoleAccessLightBox(featureRoleAccessViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as FeatureRoleAccessViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(5, viewModel.Roles.Count);
            Assert.AreEqual(5, viewModel.CompaniesData.Count);
            Assert.AreEqual(1, viewModel.CompanyId);
            Assert.AreEqual(1, viewModel.FeatureId);
            Assert.AreEqual("Feature 1", viewModel.FeatureName);
        }

        /// <summary>
        /// Scenario: When user wants to save the feature access role access with not valid data
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void LoadSaveFeatureRoleAccessLightBoxBadRequestTest()
        {
            // Act
            var actual = _target.LoadAddFeatureRoleAccessLightBox(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user wants to save the feature access role access with valid data
        /// Expectation: Result should be success. 
        /// </summary>
        [TestMethod]
        public void SaveFeatureRoleAccessSuccessTest()
        {
            //Arrange
            var featureRoleAccessViewModel = new FeatureRoleAccessViewModel { CompanyId = 1, FeatureId = 1, FeatureName = "Feature 1", Role = "LI_Admin" };
            MockFeaturesSettingServiceProxy.Expect(x => x.SaveFeatureRoleAccess(FeatureRoleAccessData)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.SaveFeatureRoleAccess(featureRoleAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user wants to save the feature access role access with not valid data
        /// Expectation: Result should be fails and Invalid data. 
        /// </summary>
        [TestMethod]
        public void SaveFeatureRoleAccessNullTest()
        {
            //Arrange
            var featureRoleAccessViewModel = new FeatureRoleAccessViewModel { CompanyId = 1, FeatureId = 1, FeatureName = "Feature 1", Role = "" };

            // Act
            var actual = _target.SaveFeatureRoleAccess(featureRoleAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
            var frontEndActionMessage = jsonToken.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.IsNotNull(frontEndActionMessage);
            Assert.AreEqual(MessageType.Error, frontEndActionMessage.MessageType);
        }

        /// <summary>
        /// Scenario: When user wants to save the feature access role access with no role selected
        /// Expectation: Result should be fails and revert with error. 
        /// </summary>
        [TestMethod]
        public void SaveFeatureRoleAccessNullRoleCodeTest()
        {
            // Act
            var actual = _target.SaveFeatureRoleAccess(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
            var frontEndActionMessage = jsonToken.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.IsNotNull(frontEndActionMessage);
            Assert.AreEqual(MessageType.Error, frontEndActionMessage.MessageType);
        }

        /// <summary>
        /// Scenario: When user wants to save the feature access role access with valid data but data is already exist
        /// Expectation: Result should be Already_Exist with front end error message
        /// </summary>
        [TestMethod]
        public void SaveFeatureRoleAccessAlreadyExistTest()
        {
            //Arrange
            var featureRoleAccessViewModel = new FeatureRoleAccessViewModel { CompanyId = 1, FeatureId = 1, FeatureName = "Feature 1", Role = "LI_Admin" };
            MockFeaturesSettingServiceProxy.Expect(x => x.SaveFeatureRoleAccess(FeatureRoleAccessData)).Return(ResponseStatus.AlreadyExist).IgnoreArguments();

            // Act
            var actual = _target.SaveFeatureRoleAccess(featureRoleAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
            var frontEndActionMessage = jsonToken.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.IsNotNull(frontEndActionMessage);
            Assert.AreEqual(MessageType.Error, frontEndActionMessage.MessageType);
            Assert.AreEqual(ResponseStatus.AlreadyExist, frontEndActionMessage.Message);
        }

        /// <summary>
        /// Scenario: When user wants to save the feature access role access with invalid data 
        /// Expectation: Result should be Error with front end error message
        /// </summary>
        [TestMethod]
        public void SaveFeatureRoleAccessErrorTest()
        {
            //Arrange
            var featureRoleAccessViewModel = new FeatureRoleAccessViewModel { CompanyId = 1, FeatureId = 0, FeatureName = "Feature 1", Role = "LI_Admin" };
            MockFeaturesSettingServiceProxy.Expect(x => x.SaveFeatureRoleAccess(FeatureRoleAccessData)).Return(ResponseStatus.InError).IgnoreArguments();

            // Act
            var actual = _target.SaveFeatureRoleAccess(featureRoleAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
            var frontEndActionMessage = jsonToken.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.IsNotNull(frontEndActionMessage);
            Assert.AreEqual(MessageType.Error, frontEndActionMessage.MessageType);
            Assert.AreEqual(ResponseStatus.InError, frontEndActionMessage.Message);
        }

        /// <summary>
        /// Scenario: When user click save button in feature user access light box
        /// Expectation: If Success then give success true in light box result
        /// </summary>
        [TestMethod]
        public void SaveFeatureUserSuccessTest()
        {
            //Arrange
            var featureUserAccessSettingsContent = new FeatureUserAccessData { UserId = 1, CompanyId = 1, Id = 0, LogOnUserId = 1 };
            var featureUserAccessSettingViewModel = new FeatureUserAccessViewModel { UserId = 1, Id = 0, CompanyId = 1, FeatureId = 1, FeatureName = "feature1", CompaniesData = null, UsersData = null };
            MockFeaturesSettingServiceProxy.Expect(x => x.SaveFeatureUserAccess(featureUserAccessSettingsContent)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.SaveFeatureUserAccess(featureUserAccessSettingViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user click  save button in feature user access light box
        /// Expectation: If user alerady access then give error message in light box result
        /// </summary>
        [TestMethod]
        public void SaveFeatureUserAlreadyExistTest()
        {
            //Arrange
            var featureUserAccessSettingsContent = new FeatureUserAccessData { UserId = 1, CompanyId = 1, Id = 0, LogOnUserId = 1 };
            var featureUserAccessSettingViewModel = new FeatureUserAccessViewModel { UserId = 1, Id = 0, CompanyId = 1, FeatureId = 1, FeatureName = "feature1", CompaniesData = null, UsersData = null };
            MockFeaturesSettingServiceProxy.Expect(x => x.SaveFeatureUserAccess(featureUserAccessSettingsContent)).Return(ResponseStatus.AlreadyExist).IgnoreArguments();

            // Act
            var actual = _target.SaveFeatureUserAccess(featureUserAccessSettingViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var model = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.AreEqual(ResponseStatus.AlreadyExist, model.Message);
        }

        /// <summary>
        /// Scenario: When user click save button in feature user access light box
        /// Expectation: If user data is invalid  then give error message  in light box result
        /// </summary>
        [TestMethod]
        public void SaveFeatureUserInvalidDataTest()
        {
            // Act
            var actual = _target.SaveFeatureUserAccess(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var model = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.AreEqual(TextResources.InvalidData, model.Message);
        }

        /// <summary>
        /// Scenario: When user click  save button in feature company access light box
        /// Expectation: If access then give success true in light box result
        /// </summary>
        [TestMethod]
        public void SaveFeatureCompanySuccessTest()
        {
            //Arrange
            var featureCompanyAccessSettingsContent = new FeatureCompanyAccessData { CompanyId = 1, Id = 1, LogOnUserId = 1 };
            var featureCompanyAccessSettingViewModel = new FeatureCompanyAccessViewModel { Id = 0, CompanyId = 1, FeatureId = 1, FeatureName = "feature1", CompaniesData = null };
            MockFeaturesSettingServiceProxy.Expect(x => x.SaveFeatureCompanyAccess(featureCompanyAccessSettingsContent)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.SaveFeatureCompanyAccess(featureCompanyAccessSettingViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: When user click  save button in feature company access light box
        /// Expectation: If company alerady access then give error message in light box result
        /// </summary>
        [TestMethod]
        public void SaveFeatureCompanyAlreadyExistTest()
        {
            //Arrange
            var featureCompanyAccessSettingsContent = new FeatureCompanyAccessData { CompanyId = 1, Id = 1, LogOnUserId = 1 };
            var featureCompanyAccessSettingViewModel = new FeatureCompanyAccessViewModel() { Id = 1, CompanyId = 1, FeatureId = 1, FeatureName = "feature1", CompaniesData = null, };
            MockFeaturesSettingServiceProxy.Expect(x => x.SaveFeatureCompanyAccess(featureCompanyAccessSettingsContent)).Return(ResponseStatus.AlreadyExist).IgnoreArguments();

            // Act
            var actual = _target.SaveFeatureCompanyAccess(featureCompanyAccessSettingViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var model = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.AreEqual(ResponseStatus.AlreadyExist, model.Message);
        }

        /// <summary>
        /// Scenario: When user click  save button in feature company access light box
        /// Expectation: If company access data is invalid  then give error message  in light box result
        /// </summary>
        [TestMethod]
        public void SaveFeatureCompanyInvalidDataTest()
        {
            // Act
            var actual = _target.SaveFeatureCompanyAccess(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var model = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.AreEqual(TextResources.InvalidData, model.Message);
        }

        /// <summary>
        /// Scenario: When user type some thing in user list autocomplete
        /// Expectation: If companyId is Zero then  autocomplete suggestion gives null
        /// </summary>
        [TestMethod]
        public void AutoCompleteUserDepartmentListNullTest()
        {
            //Arrange
            const int companyId = 0;
            const int featureId = 0;

            // Act
            var actual = _target.AutoCompleteUserList(string.Empty, companyId, featureId) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: When user type some thing in user list autocomplete
        /// Expectation: If companyId is Zero then  autocomplete suggestion gives null
        /// </summary>
        [TestMethod]
        public void AutoCompleteUserDepartmentListTest()
        {
            //Arrange
            const int companyId = 1;
            const string searchtext = "Ram";
            const int featureId = 1;
            MockUserManagementServiceProxy.Expect(x => x.GetUserAutoCompleteListForFeatureAccess(searchtext, 1, 1)).Return(UserData);

            // Act
            var actual = _target.AutoCompleteUserList(searchtext, companyId, featureId) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.Suggestions.Count);
        }

        /// <summary>
        /// Scenario: When user cilck on open feature company access ligth box button
        /// Expectation: If feature Id is grater then Zero then given featurecompamyaccessviewmodel with  active company list
        /// </summary>
        [TestMethod]
        public void LoadSaveFeatureCompanyAccessLightBoxTest()
        {
            //Arrange
            var featureCompanyAccessSettingViewModel = new FeatureCompanyAccessViewModel() { Id = 1, CompanyId = 1, FeatureId = 1, FeatureName = "feature1", CompaniesData = CompanyData, };
            MockCompanyManagementServiceProxy.Expect(x => x.GetActiveCompaniesForFeatureAccess(featureCompanyAccessSettingViewModel.FeatureId)).Return(CompanyData);

            // Act
            var actual = _target.LoadAddFeatureCompanyAccessLightBox(featureCompanyAccessSettingViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as FeatureCompanyAccessViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(model.CompaniesData.Count, CompanyData.Count);
        }

        /// <summary>
        /// Scenario: When user cilck on open feature company access ligth box button
        /// Expectation: If modal is null then then  given bad request error
        /// </summary>
        [TestMethod]
        public void LoadSaveFeatureCompanyAccessLightBadRequestBoxTest()
        {
            // Act
            var actual = _target.LoadAddFeatureCompanyAccessLightBox(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user cilck on open feature user access ligth box button
        /// Expectation: If feature Id is grater then Zero then given featureuseraccessviewmodel with  active company list
        /// </summary>
        [TestMethod]
        public void LoadSaveFeatureUserAccessLightBoxTest()
        {
            //Arrange
            var featureUserAccessSettingViewModel = new FeatureUserAccessViewModel { UserId = 1, Id = 0, CompanyId = 1, FeatureId = 1, FeatureName = "feature1", CompaniesData = null, UsersData = null };
            MockCompanyManagementServiceProxy.Expect(x => x.GetActiveCompaniesForFeatureAccess(featureUserAccessSettingViewModel.FeatureId)).Return(CompanyData);

            // Act
            var actual = _target.LoadAddFeatureUserAccessLightBox(featureUserAccessSettingViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as FeatureUserAccessViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(model.CompaniesData.Count, CompanyData.Count);
        }

        /// <summary>
        /// Scenario: When user cilck on open feature user access ligth box button
        /// Expectation: If modal is null then then  given bad request error
        /// </summary>
        [TestMethod]
        public void LoadSaveFeatureUserAccessLightBadRequestBoxTest()
        {
            // Act
            var actual = _target.LoadAddFeatureUserAccessLightBox(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the features list response.
        /// </summary>
        /// <value>
        /// The features list response.
        /// </value>
        private static ICollection<FeatureData> FeaturesAccessResponse
        {
            get
            {
                return new List < FeatureData >
                {
                    new FeatureData {FeatureCode = "F1", FeatureName = "Feature 1", IsEnabled = true, Remarks = "This is feature 1"},
                    new FeatureData {FeatureCode = "F2", FeatureName = "Feature 2", IsEnabled = false, Remarks = "This is feature 2"},
                    new FeatureData {FeatureCode = "F3", FeatureName = "Feature 3", IsEnabled = false, Remarks = "This is feature 3"},
                    new FeatureData {FeatureCode = "F4", FeatureName = "Feature 4", IsEnabled = true, Remarks = "This is feature 4"},
                    new FeatureData {FeatureCode = "F5", FeatureName = "Feature 5", IsEnabled = false, Remarks = "This is feature 5"}
                };
            }
        }

        /// <summary>
        /// Gets the feature access company list response.
        /// </summary>
        /// <value>
        /// The feature access company list response.
        /// </value>
        private static ICollection<FeatureCompanyAccess> FeatureAccessCompanyResponse
        {
            get
            {
                return new List<FeatureCompanyAccess>
                {
                    new FeatureCompanyAccess {Id = 1, CompanyId = 1, CompanyName = "Microsoft Corporation"},
                    new FeatureCompanyAccess {Id = 2, CompanyId = 1, CompanyName = "Test Company"},
                    new FeatureCompanyAccess {Id = 3, CompanyId = 1, CompanyName = "Sagar Test Company"}
                };
            }
        }

        /// <summary>
        /// Gets the feature access user list response.
        /// </summary>
        /// <value>
        /// The feature access user list response.
        /// </value>
        private static ICollection<FeatureUserAccess> FeatureAccessUserResponse
        {
            get
            {
                return new List<FeatureUserAccess>
                {
                    new FeatureUserAccess {Id = 1, CompanyId = 1, CompanyName = "Microsoft Corporation",UserId = 1,UserName = "Ronit"},
                    new FeatureUserAccess {Id = 2, CompanyId = 1, CompanyName = "Test Company",UserId = 2,UserName = "Rahul"},
                    new FeatureUserAccess {Id = 3, CompanyId = 1, CompanyName = "Sagar Test Company",UserId = 3,UserName = "Amit"}
                };
            }
        }

        /// <summary>
        /// Gets the feature access roles list response.
        /// </summary>
        /// <value>
        /// The feature access roles list response.
        /// </value>
        private static ICollection<FeatureRoleAccess> FeatureAccessRolesResponse
        {
            get
            {
                return new List<FeatureRoleAccess>
                {
                    new FeatureRoleAccess {Id = 1, CompanyId = 1, CompanyName = "Microsoft Corporation", Role = "LI Admin", Code = "ROLE_LI_Admin"},
                    new FeatureRoleAccess {Id = 2, CompanyId = 1, CompanyName = "Test Company", Role = "Company Admin", Code = "ROLE_Comp_Admin"},
                    new FeatureRoleAccess {Id = 3, CompanyId = 1, CompanyName = "Sagar Test Company", Role = "User", Code = "ROLE_User"}
                };
            }
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        private static List<CompanyData> Companies
        {
            get
            {
                return new List<CompanyData>
                {
                    new CompanyData {CompanyId = 1, CompanyName = "Microsoft Corporation"},
                    new CompanyData {CompanyId = 2, CompanyName = "Test Company"},
                    new CompanyData {CompanyId = 3, CompanyName = "Sagar Test Company"},
                    new CompanyData {CompanyId = 4, CompanyName = "Test Company Dhaval"},
                    new CompanyData {CompanyId = 5, CompanyName = "M V Company"}
                };
            }
        }

        /// <summary>
        /// Gets the security roles.
        /// </summary>
        /// <value>
        /// The security roles.
        /// </value>
        private static ICollection<SecurityRole> SecurityRoles
        {
            get
            {
                return new List<SecurityRole>
                {
                    new SecurityRole {Code = "LI_Admin", Name = "Super Administrator"},
                    new SecurityRole {Code = "Comp_Admin", Name = "Company Administrator"},
                    new SecurityRole {Code = "LI_CMS", Name = "CMS Administrator"},
                    new SecurityRole {Code = "LI_Tech", Name = "Technical Administrator"},
                    new SecurityRole {Code = "LI_THESAURUS", Name = "Thesaurus Administrator"}
                };
            }
        }

        /// <summary>
        /// Gets the feature role access data.
        /// </summary>
        /// <value>
        /// The feature role access data.
        /// </value>
        public static FeatureRoleAccessData FeatureRoleAccessData
        {
            get { return new FeatureRoleAccessData { Role = "LI_Admin", CompanyId = 1, Id = 1, CreatedDate = DateTime.Now, LogOnUserId = 1 }; }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        public static List<CompanyData> CompanyData
        {
            get
            {
                return new List<CompanyData>
                    {
                        new CompanyData{CompanyId = 1,CompanyName = "comp1",CompanyType = "GOVERNMENT"}
                    };
            }
        }

        /// <summary>
        /// Gets the application users.
        /// </summary>
        /// <value>
        /// The application users.
        /// </value>
        private static List<AppUser> UserData
        {
            get
            {
                var appUserList = new List<AppUser>();
                {
                    var appUser = new AppUser { FullName = "test", Email = "test@test.com" };
                    appUserList.Add(appUser);
                }
                return appUserList;
            }
        }

        #endregion
    }
}