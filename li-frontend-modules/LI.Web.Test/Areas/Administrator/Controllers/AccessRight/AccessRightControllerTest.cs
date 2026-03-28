using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.Controllers.AccessRight;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.AccessRight
{
    /// <summary>
    /// Test class for access right controller
    /// </summary>
    [TestClass]
    public class AccessRightControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private AccessRightController _target;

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
            _target = new AccessRightController
            {
                CompanyManagementService = MockCompanyManagementServiceProxy,
                AccessRightsService = MockAccessRightsServiceProxy,
                AccessRightsProfileManagementService = MockAccessRightsProfileManagementServiceProxy,
                UserManagementService = MockUserManagementServiceProxy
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
        /// Scenario: Test load add access right profile action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadAddAccessRightProfileLightBoxTest()
        {
            //Arrange
            const int profileId = 4;
            MockAccessRightsServiceProxy.Expect(x => x.GetProfilesByPublisher(3)).Return(AccessRightProfiles).IgnoreArguments();

            // Act
            var actual = _target.LoadAddAccessRightsProfileLightBox(AccessRightProfileViewModel) as PartialViewResult;

            //Assert
            var viewModel = actual.Model as AccessRightProfileViewModel;
            if (viewModel != null)
            {
                Assert.AreEqual(profileId, viewModel.Id);
            }
        }

        /// <summary>
        /// Scenario: Test load add access right profileo action 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadAddAccessRightProfileBadRequestTest()
        {
            //Act
            var actual = _target.LoadAddAccessRightsProfileLightBox(AccessRightProfileViewModelWithoutPublisherId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test load delete access right profile action 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadDeleteAccessRightProfileBadRequestTest()
        {
            //Act
            var actual = _target.LoadDeleteAccessRightsProfileLightBox(AccessRightProfileNullViewModels) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test load delete access right profile action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteAccessRightProfileLightBoxTest()
        {
            //Arrange
            const int profileId = 4;

            // Act
            var actual = _target.LoadDeleteAccessRightsProfileLightBox(AccessRightProfileViewModels) as PartialViewResult;

            //Assert
            var viewModel = actual.Model as List<AccessRightProfileViewModel>;
            if (viewModel != null)
            {
                Assert.AreEqual(profileId, viewModel[0].Id);
            }
        }

        /// <summary>
        /// Scenario: Test save access right profile action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveAccessRightProfileTest()
        {
            //Arrange
            _target.ModelState.AddModelError("accessRightProfileViewModel.Name", @"profile name is required");
            MockAccessRightsProfileManagementServiceProxy.Expect(x => x.SaveAccessRightsProfile(AccessRightProfileRequestWithProfileId)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.SaveAccessRightsProfile(AccessRightProfileViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AccessRightProfileViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.MessageStatus);
        }

        /// <summary>
        /// Scenario: Test save access right profile action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveAccessRightProfileDuplicateTest()
        {
            //Arrange
            _target.ModelState.AddModelError("accessRightProfileViewModel.Name", @"profile name is required");
            MockAccessRightsProfileManagementServiceProxy.Expect(x => x.SaveAccessRightsProfile(AccessRightProfileRequestWithoutProfileId)).Return(ResponseStatus.Duplicate).IgnoreArguments();

            // Act
            var actual = _target.SaveAccessRightsProfile(AccessRightProfileViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AccessRightProfileViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(true, model.MessageStatus);
        }

        /// <summary>
        /// Scenario: Test save access right profile action without profile id.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveAccessRightProfileWithoutProfileIdTest()
        {
            //Arrange
            _target.ModelState.AddModelError("accessRightProfileViewModel.Name", @"profile name is required");

            // Act
            var actual = _target.SaveAccessRightsProfile(AccessRightProfileViewModelWithoutProfileId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AccessRightProfileViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(true, model.MessageStatus);
        }

        /// <summary>
        /// Scenario: Test delete access right profile not found action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteAccessRightProfileNotFoundTest()
        {
            //Arrange
            var profileIds = new List<int> { 1, 2, 3 };
            MockAccessRightsProfileManagementServiceProxy.Expect(x => x.DeleteAccessRightsProfile(DeleteAccessRightProfileRequest)).Return(ResponseStatus.NotFound).IgnoreArguments();

            // Act
            var actual = _target.DeleteAccessRightsProfile(profileIds, 3) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test delete access right profile action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteAccessRightProfileTest()
        {
            //Arrange
            var profileIds = new List<int> { 1, 2, 3 };
            MockAccessRightsProfileManagementServiceProxy.Expect(x => x.DeleteAccessRightsProfile(DeleteAccessRightProfileRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.DeleteAccessRightsProfile(profileIds, 3) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test delete access right profile action 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteAccessRightProfileBadRequestTest()
        {
            //Arrange
            var profileIds = new List<int>();

            //ActS
            var actual = _target.DeleteAccessRightsProfile(profileIds, 4) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index action for specific company.
        /// Expectation: Retrieving all publisher details.
        /// </summary>
        [TestMethod]
        public void IndexCompanyTest()
        {
            //Arrange
            const int companyId = 615;
            MockAccessRightsServiceProxy.Expect(x => x.GetPublishersByCompany(companyId)).Return(PublishersByCompany);
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return("Test-Company");
            MockCompanyManagementServiceProxy.Expect(x => x.IsValidCompanyForSyncRights(companyId)).Return(true);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.Index(companyId, null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AccessRightViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.Publishers.Count, "Publisher count is not same");
            var publisher = (List<AccessRightPublisher>)model.Publishers;
            Assert.AreEqual(0, publisher[0].Id, "Publisher Id is not equal");
            Assert.AreEqual("--", publisher[0].Name, "Publisher name is not equal");
            Assert.AreEqual("NAN", publisher[0].AccessStatus, "Publisher is not active");
            Assert.AreEqual(false, publisher[0].IsContractDefined, "publisher contract is not equal");
            Assert.AreEqual(string.Empty, publisher[0].InvoicingMethod, "publisher invoice type is not equal");
            Assert.AreEqual(string.Empty, publisher[0].Remark, "publisher invoice type is not equal");
            Assert.AreEqual(true, publisher[0].IsActive, "Publisher is not active");
            Assert.AreEqual(504, publisher[0].AccessCount, "Access count is not equal");
            Assert.AreEqual(3, publisher[0].SubSiteCount, "Sub site count is not equal");
            Assert.AreEqual(3, publisher[1].Id, "Publisher Id is not equal");
            Assert.AreEqual("Ars Aequi", publisher[1].Name, "Publisher name is not equal");
            Assert.AreEqual("ALL", publisher[1].AccessStatus, "Publisher is not active");
            Assert.AreEqual(false, publisher[1].IsContractDefined, "publisher contract is not equal");
            Assert.AreEqual("Uitgever", publisher[1].InvoicingMethod, "publisher invoice type is not equal");
            Assert.AreEqual("Remark-1", publisher[1].Remark, "publisher invoice type is not equal");
            Assert.AreEqual(true, publisher[1].IsActive, "Publisher is not active");
            Assert.AreEqual(3, publisher[1].AccessCount, "Access count is not equal");
            Assert.AreEqual(3, publisher[1].SubSiteCount, "Sub site count is not equal");
            Assert.AreEqual(48, publisher[2].Id, "Publisher Id is not equal");
            Assert.AreEqual("Dirkzwager", publisher[2].Name, "Publisher name is not equal");
            Assert.AreEqual("PARTIAL", publisher[2].AccessStatus, "Publisher is not active");
            Assert.AreEqual(true, publisher[2].IsContractDefined, "publisher contract is not equal");
            Assert.AreEqual("Jongbloed", publisher[2].InvoicingMethod, "publisher invoice type is not equal");
            Assert.AreEqual("Remark-2", publisher[2].Remark, "publisher invoice type is not equal");
            Assert.AreEqual(false, publisher[2].IsActive, "Publisher is not active");
            Assert.AreEqual(70, publisher[2].AccessCount, "Access count is not equal");
            Assert.AreEqual(3, publisher[2].SubSiteCount, "Sub site count is not equal");
            Assert.AreEqual("Test-Company", model.CompanyName, "Company name is not same");
        }

        /// <summary>
        /// Scenario: Test Index action for specific user.
        /// Expectation: Retrieving publisher based on assigned access codes.
        /// </summary>
        [TestMethod]
        public void IndexUserTest()
        {
            //Arrange
            const int companyId = 615;
            const int userId = 11845;
            MockAccessRightsServiceProxy.Expect(x => x.GetPublishersByUser(userId, companyId)).Return(PublishersByUser);
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(userId)).Return(UserDetail);
            MockCompanyManagementServiceProxy.Expect(x => x.IsValidCompanyForSyncRights(companyId)).Return(true);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.Index(companyId, userId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AccessRightViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.Publishers.Count, "Publisher count is not same");
            var publisher = (List<AccessRightPublisher>)model.Publishers;
            Assert.AreEqual(3, publisher[0].Id, "Publisher Id is not equal");
            Assert.AreEqual("Ars Aequi", publisher[0].Name, "Publisher name is not equal");
            Assert.AreEqual("ALL", publisher[0].AccessStatus, "Publisher is not active");
            Assert.AreEqual(false, publisher[0].IsContractDefined, "publisher contract is not equal");
            Assert.AreEqual("Uitgever", publisher[0].InvoicingMethod, "publisher invoice type is not equal");
            Assert.AreEqual("Remark-1", publisher[0].Remark, "publisher invoice type is not equal");
            Assert.AreEqual(true, publisher[0].IsActive, "Publisher is not active");
            Assert.AreEqual(3, publisher[0].AccessCount, "Access count is not equal");
            Assert.AreEqual(3, publisher[0].SubSiteCount, "Sub site count is not equal");
            Assert.AreEqual("Test-Company", model.CompanyName, "Company name is not same");
            Assert.AreEqual("Test-User", model.UserName, "User name is not same");
        }

        /// <summary>
        /// Scenario: Test Index action for Unauthorized access.
        /// Expectation: http status 401 return.
        /// </summary>
        [TestMethod]
        public void IndexUserUnauthorizedTest()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 11845;
            MockAccessRightsServiceProxy.Expect(x => x.GetPublishersByUser(userId, companyId)).Return(PublishersByUser);
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(userId)).Return(UserDetail);
            MockUserManagementServiceProxy.Expect(x => x.IsAccessibleUser(11810, 114186)).Return(false);
            MockCompanyManagementServiceProxy.Expect(x => x.IsValidCompanyForSyncRights(companyId)).Return(true);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });

            //Act
            var actual = _target.Index(companyId, userId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.Unauthorized, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index action for Unauthorized access.
        /// Expectation: HTTP status 401 and UserDeviationAccessCodes TempData removed.
        /// </summary>
        [TestMethod]
        public void IndexWhenUserDeviationAccessCodesInTempDataShouldRemoveTempData()
        {

            _target.TempData[GeneralTempDataKeyName.UserDeviationAccessCodes] = DeviateAccessCodes;

            // Act
            var actual = _target.Index(null, null) as ViewResult;

            // Assert
            Assert.IsNull(actual.TempData[GeneralTempDataKeyName.UserDeviationAccessCodes]);
        }

        /// <summary>
        /// Scenario: Test method for verifying that the Index action returns an Unauthorized status code
        /// when the user is not accessible.
        /// Expectation: The expected response should be an Unauthorized status code.
        /// </summary>
        [TestMethod]
        public void IndexWhenUserIsNotAccessibleShouldReturnUnauthorizedStatusCode()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 11845;
            MockAccessRightsServiceProxy.Expect(x => x.GetPublishersByUser(userId, companyId)).Return(PublishersByUser);
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(userId)).Return(UserDetail);
            MockUserManagementServiceProxy.Expect(x => x.IsAccessibleUser(11810, 114186)).Return(false);
            MockCompanyManagementServiceProxy.Expect(x => x.IsValidCompanyForSyncRights(companyId)).Return(true);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });

            // Act
            var result = _target.Index(null, 123) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for Unauthorized access.
        /// Expectation: http status 401 return.
        /// </summary>
        [TestMethod]
        public void AccessCodesByPublisherUnauthorizedTest()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 114186;
            const int id = 3;
            SessionManager.CompanyId = 2;
            MockUserManagementServiceProxy.Expect(x => x.IsAccessibleUser(11810, userId)).Return(false);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });

            //Act
            var actual = _target.GetAccessCodesByPublisher(id, companyId, userId, string.Empty) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index action for specific user..
        /// Expectation: Result should be null when no access assigned.
        /// </summary>
        [TestMethod]
        public void IndexUserNoPublisherTest()
        {
            //Arrange
            const int companyId = 615;
            const int userId = 11845;
            MockAccessRightsServiceProxy.Expect(x => x.GetPublishersByUser(userId, companyId)).Return(null);
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(userId)).Return(UserDetail);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.Index(companyId, userId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AccessRightViewModel;
            Assert.IsNotNull(model);
            Assert.IsNull(model.Publishers, "Publisher is not null");
            Assert.AreEqual("Test-Company", model.CompanyName, "Company name is not same");
            Assert.AreEqual("Test-User", model.UserName, "User name is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminAccessRightNoAccessCodeAssignedMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying retrieval of sources,access code and subsite 
        /// access assignment based on provided search term. 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesByPublisherSearchTextTest()
        {
            //Arrange
            const int companyId = 615;
            MockAccessRightsServiceProxy.Expect(x => x.GetAccessCodesByPublisher(null, companyId, null, "AB_BC")).Return(AcessCodesForSearchText);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetAccessCodesByPublisher(null, companyId, null, "AB_BC") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as List<AccessCodeViewModel>;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(2, jsonData.Count, "Access Code count is not equal");
            Assert.AreEqual(3, jsonData[0].SubSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[0].Sources.Count, "Source count is not equal");
            Assert.AreEqual(473, jsonData[0].Id, "Access code id is not equal");
            Assert.AreEqual("AB_BC_CD_DE_1", jsonData[0].Code, "Access code is not equal");
            Assert.AreEqual(true, jsonData[0].HasAccess, "Access code assignment is not equal");
            Assert.AreEqual(true, jsonData[0].HasAccessToAll, "Access code assignment to all user is not equal");
            Assert.AreEqual(false, jsonData[0].IsExcluded, "Access code exclude value is not equal");
            var sources = (List<AccessRightSource>)jsonData[0].Sources;
            var subSites = (List<SubSiteAccess>)jsonData[0].SubSites;
            Assert.IsNull(null, sources[0].Name, "Source name is not null");
            Assert.IsNull(null, sources[0].DisplayCode, "Display is not null");
            Assert.AreEqual(true, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[0].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(false, subSites[1].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(false, subSites[2].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[1].Sources.Count, "Source count is not equal");
            Assert.AreEqual(474, jsonData[1].Id, "Access code id is not equal");
            Assert.AreEqual("AB_BC_CD_DE_2", jsonData[1].Code, "Access code is not equal");
            Assert.AreEqual(false, jsonData[1].HasAccess, "Access code assignment is not equal");
            Assert.AreEqual(false, jsonData[1].HasAccessToAll, "Access code assignment to all user is not equal");
            Assert.AreEqual(false, jsonData[1].IsExcluded, "Access code exclude value is not equal");
            sources = (List<AccessRightSource>)jsonData[1].Sources;
            subSites = (List<SubSiteAccess>)jsonData[1].SubSites;
            Assert.IsNull(null, sources[0].Name, "Source name is not null");
            Assert.IsNull(null, sources[0].DisplayCode, "Display is not null");
            Assert.AreEqual(true, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[0].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(false, subSites[1].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(false, subSites[2].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub Site assignment is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying retrieval of access codes, sources, and subsite access
        /// assignment based on provided publisher ID, company ID, and search term.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesByPublisherCompanyTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            MockAccessRightsServiceProxy.Expect(x => x.GetAccessCodesByPublisher(publisherId, companyId, null, string.Empty)).Return(CompanyAcessCodesData);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetAccessCodesByPublisher(publisherId, companyId, null, string.Empty) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as List<AccessCodeViewModel>;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(3, jsonData.Count, "Access Code count is not equal");
            var sources = (List<AccessRightSource>)jsonData[0].Sources;
            var subSites = (List<SubSiteAccess>)jsonData[0].SubSites;
            Assert.AreEqual(3, subSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[0].Sources.Count, "Source count is not equal");
            Assert.AreEqual(135, jsonData[0].Id, "Access code id is not equal");
            Assert.AreEqual("ARS_AAK", jsonData[0].Code, "Access code is not equal");
            Assert.AreEqual(true, jsonData[0].HasAccess, "Access code assignment is not equal");
            Assert.AreEqual(true, jsonData[0].HasAccessToAll, "Access code assignment to all user is not equal");
            Assert.AreEqual(false, jsonData[0].IsExcluded, "Access code exclude value is not equal");
            Assert.AreEqual("Ars Aequi KwartaalSignaal", sources[0].Name, "Source name is not equal");
            Assert.AreEqual("AAK", sources[0].DisplayCode, "Display code is not equal");
            Assert.AreEqual(true, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[0].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[1].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(true, subSites[1].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[2].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(true, subSites[2].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual("Eind 7-8-2016", jsonData[0].ContractMessage, "Contract message is not equal");
            sources = (List<AccessRightSource>)jsonData[1].Sources;
            subSites = (List<SubSiteAccess>)jsonData[1].SubSites;
            Assert.AreEqual(3, subSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[1].Sources.Count, "Source count is not equal");
            Assert.AreEqual(136, jsonData[1].Id, "Access code id is not equal");
            Assert.AreEqual("ARS_AA", jsonData[1].Code, "Access code is not equal");
            Assert.AreEqual(false, jsonData[1].HasAccess, "Access code assignment is not equal");
            Assert.AreEqual(false, jsonData[1].HasAccessToAll, "Access code assignment to all user is not equal");
            Assert.AreEqual(false, jsonData[1].IsExcluded, "Access code exclude value is not equal");
            Assert.AreEqual("Ars Aequi Maandblad", sources[0].Name, "Source name is not equal");
            Assert.AreEqual("AA", sources[0].DisplayCode, "Display code is not equal");
            Assert.AreEqual(true, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[0].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[1].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[2].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub Site assignment is not equal");
            sources = (List<AccessRightSource>)jsonData[2].Sources;
            subSites = (List<SubSiteAccess>)jsonData[2].SubSites;
            Assert.AreEqual(3, subSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[2].Sources.Count, "Source count is not equal");
            Assert.AreEqual(143, jsonData[2].Id, "Access code id is not equal");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", jsonData[2].Code, "Access code is not equal");
            Assert.AreEqual(false, jsonData[2].HasAccess, "Access code assignment is not equal");
            Assert.AreEqual(false, jsonData[2].HasAccessToAll, "Access code assignment to all user is not equal");
            Assert.AreEqual(false, jsonData[2].IsExcluded, "Access code exclude value is not equal");
            Assert.AreEqual("Juris. Media- en Informatierecht", sources[0].Name, "Source name is not equal");
            Assert.AreEqual("Jurisprudentie Media- en Informatierecht", sources[0].DisplayCode, "Display code is not equal");
            Assert.AreEqual(true, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[0].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[1].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[2].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub Site assignment is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying retrieval of sources,access code and subsite 
        ///  access for specific publisher. 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesByPublisherUserTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            const int userId = 11845;
            MockAccessRightsServiceProxy.Expect(x => x.GetAccessCodesByPublisher(publisherId, companyId, userId, string.Empty)).Return(UserAcessCodesData);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetAccessCodesByPublisher(publisherId, companyId, userId, string.Empty) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as List<AccessCodeViewModel>;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(3, jsonData.Count, "Access Code count is not equal");
            Assert.AreEqual(3, jsonData[0].SubSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[0].Sources.Count, "Source count is not equal");
            Assert.AreEqual(135, jsonData[0].Id, "Access code id is not equal");
            Assert.AreEqual("ARS_AAK", jsonData[0].Code, "Access code is not equal");
            Assert.AreEqual(true, jsonData[0].HasAccess, "Access code assignment is not equal");
            var sources = (List<AccessRightSource>)jsonData[0].Sources;
            var subSites = (List<SubSiteAccess>)jsonData[0].SubSites;
            Assert.AreEqual("Ars Aequi KwartaalSignaal", sources[0].Name, "Source name is not equal");
            Assert.AreEqual("AAK", sources[0].DisplayCode, "Display code is not equal");
            Assert.AreEqual(true, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[0].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[1].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(true, subSites[1].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[2].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(true, subSites[2].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[1].Sources.Count, "Source count is not equal");
            Assert.AreEqual(136, jsonData[1].Id, "Access code id is not equal");
            Assert.AreEqual("ARS_AA", jsonData[1].Code, "Access code is not equal");
            Assert.AreEqual(false, jsonData[1].HasAccess, "Access code assignment is not equal");
            sources = (List<AccessRightSource>)jsonData[1].Sources;
            subSites = (List<SubSiteAccess>)jsonData[1].SubSites;
            Assert.AreEqual("Ars Aequi Maandblad", sources[0].Name, "Source name is not equal");
            Assert.AreEqual("AA", sources[0].DisplayCode, "Display code is not equal");
            Assert.AreEqual(true, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[0].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[1].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[2].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[2].Sources.Count, "Source count is not equal");
            Assert.AreEqual(143, jsonData[2].Id, "Access code id is not equal");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", jsonData[2].Code, "Access code is not equal");
            Assert.AreEqual(false, jsonData[2].HasAccess, "Access code assignment is not equal");
            sources = (List<AccessRightSource>)jsonData[2].Sources;
            subSites = (List<SubSiteAccess>)jsonData[2].SubSites;
            Assert.AreEqual("Jurisprudentie Media- en Informatierecht", sources[0].DisplayCode, "Display code is not equal");
            Assert.AreEqual(true, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[0].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[1].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub Site assignment is not equal");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(true, subSites[2].IsDefault, "Sub Site mapping is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub Site assignment is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying unauthorized access. 
        /// Expectation: Expected response status should be should No access.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesNoAccessTest()
        {
            //Act
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var requestData = new SaveAccessRightRequestViewModel { PublisherIds = new List<int> { 0, 1, 3, 48 }, AccessCodeIds = new List<int> { 135, 136, 143 }, UserAccessCodes = null, Invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, InvoiceMethod = "Jongbloed", Remarks = "Remarks" } }, CompanyAccessCodes = CompanyAccessData };
            const int companyId = 615;
            var responseData = new SaveCompanyAccessRightResponse { DeviationCodes = new List<AccessCodeDeviation>(), Status = AccessRightResponseStatus.NoAccess };
            MockAccessRightsServiceProxy.Expect(x => x.SaveAccessCodesForCompany(new SaveCompanyAccessRightRequest())).Return(responseData).IgnoreArguments();
            var actual = _target.SaveAccessCodes(companyId, null, requestData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying access codes saving at company level. 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesCompanyTest()
        {
            //Arrange

            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var requestData = new SaveAccessRightRequestViewModel { PublisherIds = new List<int> { 0, 1, 3, 48 }, AccessCodeIds = new List<int> { 135, 136, 143 }, UserAccessCodes = null, Invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, InvoiceMethod = "Jongbloed", Remarks = "Remarks" } }, CompanyAccessCodes = CompanyAccessData };
            const int companyId = 615;
            var responseData = new SaveCompanyAccessRightResponse { DeviationCodes = new List<AccessCodeDeviation>(), Status = AccessRightResponseStatus.Success };
            MockAccessRightsServiceProxy.Expect(x => x.SaveAccessCodesForCompany(new SaveCompanyAccessRightRequest())).Return(responseData).IgnoreArguments();
            MockAccessRightsServiceProxy.Expect(x => x.SaveAccessRightDetails(new SaveAccessRightsDetailRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveAccessCodes(companyId, null, requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.Success, model.Status, "Response status is not equal");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminAccessRightSaveMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying access codes deviation response. 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesCompanyDeviationTest()
        {
            //Arrange

            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var requestData = new SaveAccessRightRequestViewModel { PublisherIds = new List<int> { 0, 1, 3, 48 }, AccessCodeIds = new List<int> { 135, 136, 143 }, UserAccessCodes = null, Invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, InvoiceMethod = "Jongbloed", Remarks = "Remarks" } }, CompanyAccessCodes = CompanyAccessData, Publishers = Publishers };
            const int companyId = 615;
            var responseData = new SaveCompanyAccessRightResponse { DeviationCodes = new List<AccessCodeDeviation>(), Status = AccessRightResponseStatus.AccessCodeDeviation };
            responseData.DeviationCodes = EditAccessCodeDeviationData;
            MockAccessRightsServiceProxy.Expect(x => x.SaveAccessCodesForCompany(new SaveCompanyAccessRightRequest())).Return(responseData).IgnoreArguments();

            //Act
            var actual = _target.SaveAccessCodes(companyId, null, requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.AccessCodeDeviation, model.Status, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test SaveAccessCodes action when ModelState is invalid.
        /// Expectation: HTTP status code 400 (Bad Request).
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesModelStateInvalidTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var requestData = new SaveAccessRightRequestViewModel { PublisherIds = new List<int> { 0, 1, 3, 48 }, AccessCodeIds = new List<int> { 135, 136, 143 }, UserAccessCodes = null, Invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, InvoiceMethod = "Jongbloed", Remarks = "Remarks" } }, CompanyAccessCodes = CompanyAccessData, Publishers = Publishers };
            const int companyId = 615;
            _target.ModelState.AddModelError("CompanyId", "Not a valid CompanyId");

            // Act
            var actual = _target.SaveAccessCodes(companyId, null, requestData) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying access codes saving at user level when company have only single sub site access. 
        /// Expectation: Return view model with success response.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesUserSingleSubSiteTest()
        {
            //Arrange

            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var requestData = new SaveAccessRightRequestViewModel { PublisherIds = new List<int> { 0, 1, 3, 48 }, AccessCodeIds = new List<int> { 135, 136, 143 }, UserAccessCodes = null, Invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, Remarks = "Remarks" } }, CompanyAccessCodes = null, Publishers = Publishers };
            var companyAccessCodes = new List<CompanyAccessCode> { new CompanyAccessCode { Id = 135, SubSiteId = 1, } };
            SaveAccessCodesUserCommonTest(companyAccessCodes, requestData);
        }

        /// <summary>
        /// Scenario: Test method for verifying unauthorized access. 
        /// Expectation: Expected response status should be should No access.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesInvoiceNoAccessTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var requestData = new SaveAccessRightRequestViewModel { PublisherIds = new List<int> { 0, 1, 3, 48 }, AccessCodeIds = new List<int> { 135, 136, 143 }, UserAccessCodes = null, Invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, Remarks = "Remarks" } }, CompanyAccessCodes = null, Publishers = Publishers };
            var companyAccessCodes = new List<CompanyAccessCode> { new CompanyAccessCode { Id = 135, SubSiteId = 1, } };
            const int companyId = 615;
            const int userId = 11845;
            MockAccessRightsServiceProxy.Expect(x => x.SaveAccessCodesForUser(new SaveUserAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();
            MockAccessRightsServiceProxy.Expect(x => x.GetCompanyAccessRightsDataByCompany(companyId)).Return(companyAccessCodes).IgnoreArguments();
            MockAccessRightsServiceProxy.Expect(x => x.SaveAccessRightDetails(new SaveAccessRightsDetailRequest())).Return(AccessRightResponseStatus.NoAccess).IgnoreArguments();
            //Act
            var actual = _target.SaveAccessCodes(companyId, userId, requestData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying access codes saving for user. 
        /// Expectation: Return view model with success response.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesUserTest()
        {
            //Arrange

            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var userAccessCodes = new List<UserAccessCode> { new UserAccessCode { Id = 135, IsAccess = true, SubSiteId = 2, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" }, new UserAccessCode { Id = 135, IsAccess = true, SubSiteId = 3, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" } };
            var requestData = new SaveAccessRightRequestViewModel { PublisherIds = new List<int> { 0, 1, 3, 48 }, AccessCodeIds = new List<int> { 135, 136, 143 }, UserAccessCodes = userAccessCodes, Invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, Remarks = "Remarks" } }, CompanyAccessCodes = null, Publishers = Publishers };
            var companyAccessCodes = new List<CompanyAccessCode> { new CompanyAccessCode { Id = 135, SubSiteId = 1 }, new CompanyAccessCode { Id = 135, SubSiteId = 2 }, new CompanyAccessCode { Id = 135, SubSiteId = 3 } };
            SaveAccessCodesUserCommonTest(companyAccessCodes, requestData);
        }

        private void SaveAccessCodesUserCommonTest(ICollection<CompanyAccessCode> companyAccessCodes, SaveAccessRightRequestViewModel requestData)
        {
            const int companyId = 615;
            const int userId = 11845;
            MockAccessRightsServiceProxy.Expect(x => x.SaveAccessCodesForUser(new SaveUserAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();
            MockAccessRightsServiceProxy.Expect(x => x.GetCompanyAccessRightsDataByCompany(companyId)).Return(companyAccessCodes).IgnoreArguments();
            MockAccessRightsServiceProxy.Expect(x => x.SaveAccessRightDetails(new SaveAccessRightsDetailRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveAccessCodes(companyId, userId, requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.Success, model.Status, "Response status is not equal");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminAccessRightSaveMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying unauthorized access. 
        /// Expectation: Expected response status should be should No access.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesUserNoAccessTest()
        {
            //Act
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var requestData = new SaveAccessRightRequestViewModel { PublisherIds = new List<int> { 0, 1, 3, 48 }, AccessCodeIds = new List<int> { 135, 136, 143 }, UserAccessCodes = null, Invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, InvoiceMethod = "Jongbloed", Remarks = "Remarks" } }, CompanyAccessCodes = CompanyAccessData };
            const int companyId = 615;
            const int userId = 1;
            MockAccessRightsServiceProxy.Expect(x => x.SaveAccessCodesForUser(new SaveUserAccessRightRequest())).Return(AccessRightResponseStatus.NoAccess).IgnoreArguments();
            var actual = _target.SaveAccessCodes(companyId, userId, requestData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying saving user deviation access codes. 
        /// Expectation: Expected response status should be successful.
        ///</summary>
        [TestMethod]
        public void SaveUserDeviationAccessCodeTest()
        {
            //Arrange

            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            const int companyId = 615;
            SessionManager.UserId = 1;
            var requestData = new SaveAccessCodeDeviationRequest { CompanyId = companyId, CompanyAdminId = 1 };
            _target.TempData[GeneralTempDataKeyName.UserDeviationAccessCodes] = DeviateAccessCodes;
            MockAccessRightsServiceProxy.Expect(x => x.SaveDeviatedAccessCode(requestData)).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveUserDeviationAccessCode(companyId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual.Data, "Response status is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying unauthorized access. 
        /// Expectation: Expected response status should be successful.
        ///</summary>
        [TestMethod]
        public void SaveUserDeviationNoAccessTest()
        {
            //Arrange
            const int companyId = 615;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new SaveAccessCodeDeviationRequest { CompanyId = companyId, CompanyAdminId = 1 };
            _target.TempData[GeneralTempDataKeyName.UserDeviationAccessCodes] = DeviateAccessCodes;
            MockAccessRightsServiceProxy.Expect(x => x.SaveDeviatedAccessCode(requestData)).Return(AccessRightResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.SaveUserDeviationAccessCode(companyId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying profile list.
        /// Expectation: Expected result should be access right profile list.
        /// </summary>
        [TestMethod]
        public void GetProfilesByPublisherTest()
        {
            //Arrange
            const int publisherId = 3;
            MockAccessRightsServiceProxy.Expect(x => x.GetProfilesByPublisher(publisherId)).Return(AccessRightProfileData);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetProfilesByPublisher(publisherId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as List<AccessRightProfile>;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(3, jsonData.Count, "Profile count is not equal");
            Assert.AreEqual(1, jsonData[0].Id, "Access code id is not equal");
            Assert.AreEqual("BJU-1", jsonData[0].Name, "Access code is not equal");
            Assert.AreEqual(2, jsonData[1].Id, "Access code id is not equal");
            Assert.AreEqual("BJU-2", jsonData[1].Name, "Access code is not equal");
            Assert.AreEqual(3, jsonData[2].Id, "Access code id is not equal");
            Assert.AreEqual("BJU-3", jsonData[2].Name, "Access code is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable test.
        /// Expectation: Expected result should be null.
        ///</summary>
        [TestMethod]
        public void GetProfilesByPublisherNullTest()
        {
            //Arrange
            const int publisherId = 3;
            MockAccessRightsServiceProxy.Expect(x => x.GetProfilesByPublisher(publisherId)).Return(null);

            //Act
            var actual = _target.GetProfilesByPublisher(publisherId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test method for verifying contract message when publication title  
        /// contract have an start and end date
        /// Expectation: Expected end date message
        /// </summary>
        [TestMethod]
        public void GetContractMessageWithStartAndEndDateTest()
        {
            //Arrange

            var startDate = new DateTime(2016, 01, 01, 00, 00, 00, DateTimeKind.Unspecified);
            var current = new DateTime(2016, 01, 10, 00, 00, 00, DateTimeKind.Unspecified);
            var endDate = new DateTime(2016, 01, 31, 00, 00, 00, DateTimeKind.Unspecified);

            //Act
            var pt = new PrivateType(typeof(AccessRightController));
            var actual = pt.InvokeStatic("GetContractMessage", new object[] { startDate, endDate, current }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("Eind 31-1-2016", actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying contract message when publication title  
        /// contract have an advance date.
        /// Expectation: Expected advance start date
        /// </summary>
        [TestMethod]
        public void GetContractMessageWithPublicationStartAndEndDateTest()
        {
            //Arrange
            var startDate = new DateTime(2016, 01, 10, 00, 00, 00, DateTimeKind.Unspecified);
            var current = new DateTime(2016, 01, 01, 00, 00, 00, DateTimeKind.Unspecified);
            var endDate = new DateTime(2016, 01, 31, 00, 00, 00, DateTimeKind.Unspecified);

            //Act
            var pt = new PrivateType(typeof(AccessRightController));
            var actual = pt.InvokeStatic("GetContractMessage", new object[] { startDate, endDate, current }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("Start 10-1-2016", actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying contract message when publication title  
        /// contract have an start date
        /// Expectation: Expected advance start date
        /// </summary>
        [TestMethod]
        public void GetContractMessageWithPublicationStartTest()
        {
            //Arrange
            var startDate = new DateTime(2016, 01, 10, 00, 00, 00, DateTimeKind.Unspecified);
            var current = new DateTime(2016, 01, 01, 00, 00, 00, DateTimeKind.Unspecified);
            var endDate = DateTime.MinValue;

            //Act
            var pt = new PrivateType(typeof(AccessRightController));
            var actual = pt.InvokeStatic("GetContractMessage", new object[] { startDate, endDate, current }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("Start 10-1-2016", actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying contract message when publication title  
        /// contract have end date
        /// Expectation: Expected end date
        /// </summary>
        [TestMethod]
        public void GetContractMessageWithPublicationEndTest()
        {
            //Arrange
            var startDate = DateTime.MinValue;
            var current = new DateTime(2016, 01, 01, 00, 00, 00, DateTimeKind.Unspecified);
            var endDate = new DateTime(2016, 01, 31, 00, 00, 00, DateTimeKind.Unspecified);

            //Act
            var pt = new PrivateType(typeof(AccessRightController));
            var actual = pt.InvokeStatic("GetContractMessage", new object[] { startDate, endDate, current }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("Eind 31-1-2016", actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying profile details.
        /// Expectation: Expected access right profile details.
        ///</summary>
        [TestMethod]
        public void AccessRightProfilesTest()
        {
            //Arrange
            MockAccessRightsServiceProxy.Expect(x => x.AccessRightProfiles(new List<int> { 26, 27, 39 })).Return(ProfileDetails).IgnoreArguments();

            //Act
            var actual = _target.AccessRightProfileDetails(new List<int> { 26, 27, 39 }) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Profile details is null");
            var profile = (List<AccessRightProfileDetail>)actual.Data;
            Assert.AreEqual(3, profile.Count, "Profile count is not same");
            Assert.AreEqual(1733, profile[0].AccessCodeId, "Access code id is not same");
            Assert.AreEqual(true, profile[0].IsAccessToAllUsers, "Access to all access is not same");
            Assert.AreEqual(false, profile[0].IsExcluded, "Exclude access is not same");
            Assert.AreEqual(130, profile[1].AccessCodeId, "Access code id is not same");
            Assert.AreEqual(false, profile[1].IsAccessToAllUsers, "Access to all access is not same");
            Assert.AreEqual(true, profile[1].IsExcluded, "Exclude access is not same");
            Assert.AreEqual(137, profile[2].AccessCodeId, "Access code id is not same");
            Assert.AreEqual(false, profile[2].IsAccessToAllUsers, "Access to all access is not same");
            Assert.AreEqual(false, profile[2].IsExcluded, "Exclude access is not same");
        }

        /// <summary>
        /// Scenario: Test Wolters Kluwer deviation report fetch successfully or not. 
        /// Expectation: Result should not be null ans returns success as response.
        /// </summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        public void GenerateWoltersKluwerAccessRightsDeviationReportTest()
        {
            //Arrange
            MockAccessRightsServiceProxy.Expect(x => x.GenerateWoltersKluwerAccessRightsDeviationReport(new WoltersKluwerAccessRightsDeviationRequest { CompanyId = 1, RequestedBy = 1 })).Return("success").IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.IsValidCompanyForSyncRights(1)).Return(true).IgnoreArguments();

            // Act
            var actual = _target.GenerateWoltersKluwerAccessRightsDeviationReport(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Data.ToString().ToUpperInvariant());
        }

        /// <summary>
        /// Scenario: Test Wolters Kluwer deviation report fetch successfully or not. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        public void GenerateWoltersKluwerAccessRightsDeviationReportWithInvalidCompanyIdTest()
        {
            //Arrange
            MockAccessRightsServiceProxy.Expect(x => x.GenerateWoltersKluwerAccessRightsDeviationReport(new WoltersKluwerAccessRightsDeviationRequest { CompanyId = 0, RequestedBy = 0})).Return("Failed").IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.IsValidCompanyForSyncRights(1)).Return(false).IgnoreArguments();

            // Act
            var actual = _target.GenerateWoltersKluwerAccessRightsDeviationReport(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test GenerateWoltersKluwerAccessRightsDeviationReport action with a failed response.
        /// Expectation: HTTP status code 400 (Bad Request).
        /// </summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]

        public void GenerateWoltersKluwerAccessRightsDeviationReportWithFailedResponseTest()
        {
            // Arrange
            MockAccessRightsServiceProxy.Expect(x => x.GenerateWoltersKluwerAccessRightsDeviationReport(new WoltersKluwerAccessRightsDeviationRequest { CompanyId = 1, RequestedBy = 1 })).Return("Failed").IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.IsValidCompanyForSyncRights(1)).Return(true).IgnoreArguments();

            // Act
            var actual = _target.GenerateWoltersKluwerAccessRightsDeviationReport(1) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the access right profile view model.
        /// </summary>
        /// <value>
        /// The access right profile view model.
        /// </value>
        private static AccessRightProfileViewModel AccessRightProfileViewModel
        {
            get
            {
                return new AccessRightProfileViewModel
                {
                    Id = 4,
                    PublisherId = 5,
                    Name = "abcd",
                    AccessRightProfileDetailViewModel = AccessRightProfileDetailViewModels
                };
            }
        }

        /// <summary>
        /// Gets the access right profile view model without profile identifier.
        /// </summary>
        /// <value>
        /// The access right profile view model without profile identifier.
        /// </value>
        private static AccessRightProfileViewModel AccessRightProfileViewModelWithoutProfileId
        {
            get
            {
                return new AccessRightProfileViewModel
                {
                    Id = 0,
                    PublisherId = 5,
                    Name = "abcd",
                    AccessRightProfileDetailViewModel = AccessRightProfileDetailViewModels
                };
            }
        }

        /// <summary>
        /// Gets the access right profile view model without publisher identifier.
        /// </summary>
        /// <value>
        /// The access right profile view model without publisher identifier.
        /// </value>
        private static AccessRightProfileViewModel AccessRightProfileViewModelWithoutPublisherId
        {
            get
            {
                return new AccessRightProfileViewModel
                {
                    Id = 4,
                    PublisherId = -3,
                    Name = "abcd",
                    AccessRightProfileDetailViewModel = AccessRightProfileDetailViewModels
                };
            }
        }

        /// <summary>
        /// Gets the access right profile detail view models.
        /// </summary>
        /// <value>
        /// The access right profile detail view models.
        /// </value>
        private static List<AccessRightProfileDetailViewModel> AccessRightProfileDetailViewModels
        {
            get
            {
                return new List<AccessRightProfileDetailViewModel>
                {
                  new AccessRightProfileDetailViewModel{AccessCodePublicationTitleId = 6,IsAccessToAllUsers = true,IsExcluded = false},
                  new AccessRightProfileDetailViewModel{AccessCodePublicationTitleId = 8,IsAccessToAllUsers = true,IsExcluded = true}
                };
            }
        }

        /// <summary>
        /// Gets the access right profile view model.
        /// </summary>
        /// <value>
        /// The access right profile view model.
        /// </value>
        private static List<AccessRightProfileViewModel> AccessRightProfileViewModels
        {
            get
            {
                return new List<AccessRightProfileViewModel>
                {
                    new AccessRightProfileViewModel{Id = 4,Name = "abcd"},
                    new AccessRightProfileViewModel{Id = 5,Name = "abcd1"}
                };
            }
        }

        /// <summary>
        /// Gets the access right profile null view models.
        /// </summary>
        /// <value>
        /// The access right profile null view models.
        /// </value>
        private static List<AccessRightProfileViewModel> AccessRightProfileNullViewModels
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the access right profile request with profile identifier.
        /// </summary>
        /// <value>
        /// The access right profile request with profile identifier.
        /// </value>
        private static AccessRightProfileRequest AccessRightProfileRequestWithProfileId
        {
            get
            {
                return new AccessRightProfileRequest
                {
                    Id = ProfileIds[0],
                    Name = "abc",
                    PublisherId = 5,
                    AccessRightProfileDetail = AccessRightProfileDetailRequests
                };
            }
        }

        /// <summary>
        /// Gets the access right profile request without profile identifier.
        /// </summary>
        /// <value>
        /// The access right profile request without profile identifier.
        /// </value>
        private static AccessRightProfileRequest AccessRightProfileRequestWithoutProfileId
        {
            get
            {
                return new AccessRightProfileRequest
                {
                    Id = 0,
                    Name = "abc",
                    PublisherId = 5,
                    AccessRightProfileDetail = AccessRightProfileDetailRequests
                };
            }
        }

        /// <summary>
        /// Gets the access right profile detail requests.
        /// </summary>
        /// <value>
        /// The access right profile detail requests.
        /// </value>
        private static List<AccessRightProfileDetail> AccessRightProfileDetailRequests
        {
            get
            {
                return new List<AccessRightProfileDetail>
                {
                        new AccessRightProfileDetail {AccessCodePublicationTitleId = 1, IsAccessToAllUsers = true, IsExcluded = true},
                        new AccessRightProfileDetail {AccessCodePublicationTitleId = 2, IsAccessToAllUsers = false, IsExcluded = true}
                };
            }
        }

        /// <summary>
        /// Gets the access right profiles.
        /// </summary>
        /// <value>
        /// The access right profiles.
        /// </value>
        private static List<AccessRightProfile> AccessRightProfiles
        {
            get
            {
                return new List<AccessRightProfile>
                {
                        new AccessRightProfile{Id = 1,Name = "abcd"},
                        new AccessRightProfile{Id = 2,Name = "abcd2"}
                };
            }
        }

        /// <summary>
        /// Gets the profile ids.
        /// </summary>
        /// <value>
        /// The profile ids.
        /// </value>
        private static List<int> ProfileIds
        {
            get
            {
                return new List<int> { 1, 3, 4 };
            }
        }

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <value>
        /// The publishers by company.
        /// </value>
        private static ICollection<AccessRightPublisher> PublishersByCompany
        {
            get
            {
                return new List<AccessRightPublisher>
                {
                        new AccessRightPublisher {Id = 0,Name = "--",AccessStatus = "NAN",IsContractDefined = false,InvoicingMethod = string.Empty,Remark = string.Empty,IsActive = true,AccessCount = 504,SubSiteCount = 3},
                        new AccessRightPublisher {Id = 3,Name = "Ars Aequi",AccessStatus = "ALL",IsContractDefined = false,InvoicingMethod = "Uitgever",Remark = "Remark-1",IsActive = true,AccessCount = 3,SubSiteCount = 3},
                        new AccessRightPublisher {Id = 48,Name = "Dirkzwager",AccessStatus = "PARTIAL",IsContractDefined = true,InvoicingMethod = "Jongbloed",Remark = "Remark-2",IsActive = false,AccessCount = 70,SubSiteCount = 3}
                };
            }
        }

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <value>
        /// The publishers by user.
        /// </value>
        private static ICollection<AccessRightPublisher> PublishersByUser
        {
            get
            {
                return new List<AccessRightPublisher>
                {
                    new AccessRightPublisher {Id = 3,Name = "Ars Aequi",AccessStatus = "ALL",IsContractDefined = false,InvoicingMethod = "Uitgever",Remark = "Remark-1",IsActive = true,AccessCount = 3,SubSiteCount = 3}
                };
            }
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <value>
        /// The user detail.
        /// </value>
        private static UserData UserDetail
        {
            get
            {
                return new UserData { CompanyName = "Test-Company", Name = "Test-User"};
            }
        }


        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <value>
        /// The publishers by user.
        /// </value>
        private static List<AccessCode> CompanyAcessCodesData
        {
            get
            {
                return new List<AccessCode>
                {
                        new AccessCode
                        {
                            Id = 135,Code = "ARS_AAK",HasAccess = true,HasAccessToAll = true,IsExcluded = false,ContractStartDate = new DateTime(2016,08,02, 00, 00, 00, DateTimeKind.Unspecified),ContractEndDate =new DateTime(2016,08,07, 00, 00, 00, DateTimeKind.Unspecified) ,
                            Sources  =  new List<AccessRightSource>
                            {
                                new AccessRightSource { Name = "Ars Aequi KwartaalSignaal",DisplayCode = "AAK" ,Description = "Driemaandelijks verschijnt bij het Ars Aequi Maandblad de bijlage Katern", IsActive = true },
                            },
                            SubSites = new List<SubSiteAccess>
                            {
                                   new SubSiteAccess { SubSiteCode = "LI",HasAccess = true,IsDefault = true,SubSiteId = 1},
                                   new SubSiteAccess { SubSiteCode = "PI",HasAccess = true,IsDefault = true,SubSiteId = 3},
                                   new SubSiteAccess { SubSiteCode = "TI",HasAccess = true,IsDefault = true,SubSiteId = 2}
                            }
                        },
                        new AccessCode
                        {
                            Id = 136,Code = "ARS_AA",HasAccess = false,HasAccessToAll = false,IsExcluded = false,ContractStartDate = new DateTime(2025,08,11, 00, 00, 00, DateTimeKind.Unspecified),
                            Sources  =  new List<AccessRightSource>
                            {
                                new AccessRightSource { Name = "Ars Aequi Maandblad",DisplayCode = "AA" ,Description = "Ars Aequi is Nederlands grootste juridisch vakblad. Het is een onmisbare steun voor iedere jurist en bij de juridische studie", IsActive = true },
                            },
                            SubSites = new List<SubSiteAccess>
                            {
                                   new SubSiteAccess { SubSiteCode = "LI",HasAccess = false,IsDefault = true,SubSiteId = 1},
                                   new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = true,SubSiteId = 3},
                                   new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = true,SubSiteId = 2}
                            }
                        },
                        new AccessCode
                        {
                            Id = 143,Code = "ARS_JPB_MediaEnInfo",HasAccess = false,HasAccessToAll = false,IsExcluded = false,ContractEndDate =new DateTime(2016,08,15, 00, 00, 00, DateTimeKind.Unspecified) ,
                            Sources  =  new List<AccessRightSource>
                            {
                                new AccessRightSource { Name = "Juris. Media- en Informatierecht",DisplayCode = "Jurisprudentie Media- en Informatierecht" ,Description = "De belangrijkste rechterlijke uitspraken op gebied van Media- en informatierecht (ISBN 90-6916-592-9)", IsActive = true },
                            },
                            SubSites = new List<SubSiteAccess>
                            {
                                   new SubSiteAccess { SubSiteCode = "LI",HasAccess = false,IsDefault = true,SubSiteId = 1},
                                   new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = true,SubSiteId = 3},
                                   new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = true,SubSiteId = 2}
                            }
                        },
                    };
            }
        }

        /// <summary>
        /// Gets the user acess codes data.
        /// </summary>
        /// <value>
        /// The user acess codes data.
        /// </value>
        private static List<AccessCode> UserAcessCodesData
        {
            get
            {
                return new List<AccessCode>
                {
                        new AccessCode
                        {
                            Id = 135,Code = "ARS_AAK",HasAccess = true,
                            Sources  =  new List<AccessRightSource>
                            {
                                new AccessRightSource { Name = "Ars Aequi KwartaalSignaal",DisplayCode = "AAK" ,Description = "Driemaandelijks verschijnt bij het Ars Aequi Maandblad de bijlage Katern", IsActive = true },
                            },
                            SubSites = new List<SubSiteAccess>
                            {
                                   new SubSiteAccess { SubSiteCode = "LI",HasAccess = true,IsDefault = true,SubSiteId = 1},
                                   new SubSiteAccess { SubSiteCode = "PI",HasAccess = true,IsDefault = true,SubSiteId = 3},
                                   new SubSiteAccess { SubSiteCode = "TI",HasAccess = true,IsDefault = true,SubSiteId = 2}
                            }
                        },
                        new AccessCode
                        {
                            Id = 136,Code = "ARS_AA",HasAccess = false,
                            Sources  =  new List<AccessRightSource>
                            {
                                new AccessRightSource { Name = "Ars Aequi Maandblad",DisplayCode = "AA" ,Description = "Ars Aequi is Nederlands grootste juridisch vakblad. Het is een onmisbare steun voor iedere jurist en bij de juridische studie", IsActive = true },
                            },
                            SubSites = new List<SubSiteAccess>
                            {
                                   new SubSiteAccess { SubSiteCode = "LI",HasAccess = false,IsDefault = true,SubSiteId = 1},
                                   new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = true,SubSiteId = 3},
                                   new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = true,SubSiteId = 2}
                            }
                        },
                        new AccessCode
                        {
                            Id = 143,Code = "ARS_JPB_MediaEnInfo",HasAccess = false,
                            Sources  =  new List<AccessRightSource>
                            {
                                new AccessRightSource { Name = "Juris. Media- en Informatierecht",DisplayCode = "Jurisprudentie Media- en Informatierecht" ,Description = "De belangrijkste rechterlijke uitspraken op gebied van Media- en informatierecht (ISBN 90-6916-592-9)", IsActive = true },
                            },
                            SubSites = new List<SubSiteAccess>
                            {
                                   new SubSiteAccess { SubSiteCode = "LI",HasAccess = false,IsDefault = true,SubSiteId = 1},
                                   new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = true,SubSiteId = 3},
                                   new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = true,SubSiteId = 2}
                            }
                        },
                    };
            }
        }

        /// <summary>
        /// Gets the deviate access codes.
        /// </summary>
        /// <value>
        /// The deviate access codes.
        /// </value>
        private static List<AccessCodeDeviationViewModel> DeviateAccessCodes
        {
            get
            {
                return new List<AccessCodeDeviationViewModel>
                {
                    new AccessCodeDeviationViewModel  { Mode = "DELETE" ,SubSiteId = 1, DeviationCode =  new  CompanyAccessCodeViewModel  {Id = 135,CompanyId = 615,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} }
                };
            }
        }

        /// <summary>
        /// Gets the company access rights data.
        /// </summary>
        /// <value>
        /// The company access rights data.
        /// </value>
        private static ICollection<CompanyAccessCode> CompanyAccessData
        {
            get
            {
                return new List<CompanyAccessCode>
                {
                        new CompanyAccessCode {Id = 135,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"},
                        new CompanyAccessCode {Id = 135,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"},
                        new CompanyAccessCode {Id = 135,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"},
                };
            }
        }

        /// <summary>
        /// Gets the edit access code deviation data.
        /// </summary>
        /// <value>
        /// The edit access code deviation data.
        /// </value>
        private static List<AccessCodeDeviation> EditAccessCodeDeviationData
        {
            get
            {
                return new List<AccessCodeDeviation>
                {
                        new AccessCodeDeviation {Mode = "EDIT",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                        new AccessCodeDeviation {Mode = "EDIT",SubSiteId = 2,DeviationCode = new CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                        new AccessCodeDeviation {Mode = "EDIT",SubSiteId = 3,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                };
            }
        }

        /// <summary>
        /// Gets the delete access right profile request.
        /// </summary>
        /// <value>
        /// The delete access right profile request.
        /// </value>
        private static DeleteAccessRightProfileRequest DeleteAccessRightProfileRequest
        {
            get
            {
                return new DeleteAccessRightProfileRequest
                {
                    Ids = ProfileIds,
                    PublisherId = 5
                };
            }
        }

        ///<summary>
        /// Gets the access right profile data.
        /// </summary>
        /// <value>
        /// The access right profile data.
        /// </value>
        private static ICollection<AccessRightProfile> AccessRightProfileData
        {
            get
            {
                return new List<AccessRightProfile>
                {
                        new AccessRightProfile {Id = 1,Name = "BJU-1"},
                        new AccessRightProfile {Id = 2,Name = "BJU-2"},
                        new AccessRightProfile {Id = 3,Name = "BJU-3"},
                };
            }
        }

        /// <summary>
        /// Gets the acess codes for search text.
        /// </summary>
        /// <value>
        /// The acess codes for search text.
        /// </value>
        private static List<AccessCode> AcessCodesForSearchText
        {
            get
            {
                return new List<AccessCode>
                {
                        new AccessCode
                        {
                            Id = 473,Code = "AB_BC_CD_DE_1",HasAccess = true,HasAccessToAll = true,IsExcluded = false,ContractStartDate = DateTime.MinValue,ContractEndDate =DateTime.MinValue ,
                            Sources  =  new List<AccessRightSource>
                            {
                                new AccessRightSource { IsActive = true },
                            },
                            SubSites = new List<SubSiteAccess>
                            {
                                   new SubSiteAccess { SubSiteCode = "LI",HasAccess = true,IsDefault = true,SubSiteId = 1},
                                   new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = false,SubSiteId = 3},
                                   new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = false,SubSiteId = 2}
                            }
                        },
                        new AccessCode
                        {
                            Id = 474,Code = "AB_BC_CD_DE_2",HasAccess = false,HasAccessToAll = false,IsExcluded = false,ContractStartDate = DateTime.MinValue,ContractEndDate =DateTime.MinValue ,
                            Sources  =  new List<AccessRightSource>
                            {
                                new AccessRightSource { IsActive = true },
                            },
                            SubSites = new List<SubSiteAccess>
                            {
                                   new SubSiteAccess { SubSiteCode = "LI",HasAccess = true,IsDefault = true,SubSiteId = 1},
                                   new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = false,SubSiteId = 3},
                                   new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = false,SubSiteId = 2}
                            }
                        }
                    };
            }
        }

        /// <summary>
        /// Gets the profile details.
        /// </summary>
        /// <value>
        /// The profile details.
        /// </value>
        private static ICollection<AccessRightProfileDetail> ProfileDetails
        {
            get
            {
                return new List<AccessRightProfileDetail>
                {
                    new AccessRightProfileDetail {ProfileId = 26,AccessCodeId = 1733,IsAccessToAllUsers = true,IsExcluded = false},
                    new AccessRightProfileDetail {ProfileId = 27,AccessCodeId = 130,IsAccessToAllUsers = false,IsExcluded = true},
                    new AccessRightProfileDetail {ProfileId = 39,AccessCodeId = 137,IsAccessToAllUsers = false,IsExcluded = false}
                };
            }
        }

        /// <summary>
        /// Gets the edit access code deviation data.
        /// </summary>
        /// <value>
        /// The edit access code deviation data.
        /// </value>
        private static List<AccessRightPublicationViewModel> Publishers
        {
            get
            {
                return new List<AccessRightPublicationViewModel>
                {
                        new AccessRightPublicationViewModel {AccessCodeId = 135,PublisherName ="Ars Aequi",PublicationTitleName = "Ars Aequi KwartaalSignaal" },
                };
            }
        }

        #endregion
    }
}
