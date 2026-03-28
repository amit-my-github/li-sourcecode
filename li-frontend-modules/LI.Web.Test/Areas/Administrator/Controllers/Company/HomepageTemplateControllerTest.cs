using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.Web.Areas.Administrator.Controllers.Company;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Homepage template controller test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private HomepageTemplateController _target;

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
            _target = new HomepageTemplateController
            {
                HomepageTemplateDossierService = MockHomepageTemplateDossierServiceProxy,
                HomepageTemplateService = MockHomepageTemplateServiceProxy,
                HomepageTemplateAwarenessService = MockHomepageTemplateAwarenessServiceProxy,
                HomepageTemplateSourceService = MockHomepageTemplateSourceServiceProxy,
                UserSettingService = MockUserSettingServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy

            };
            PersonalHomepageHelper.SourceService = MockSearchSourceServiceProxy;
            PersonalHomepageHelper.LawAreaService = MockLawAreaServiceProxy;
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

        #region Test Data

        /// <summary>
        /// Gets the save homepage template response success.
        /// </summary>
        /// <value>
        /// The save homepage template response success.
        /// </value>
        public static SaveHomepageTemplateResponse SaveHomepageTemplateResponseSuccess
        {
            get
            {
                var response = new SaveHomepageTemplateResponse
                {
                    Status = ResponseStatus.Success,
                    HomepageTemplateId = 1
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the save homepage template invalid.
        /// </summary>
        /// <value>
        /// The save homepage template invalid.
        /// </value>
        public static SaveHomepageTemplateResponse SaveHomepageTemplateInvalid
        {
            get
            {
                var response = new SaveHomepageTemplateResponse
                {
                    Status = ResponseStatus.Invalid,
                    HomepageTemplateId = 1
                };
                return response;
            }
        }


        /// <summary>
        /// Gets the save homepage template already exist.
        /// </summary>
        /// <value>
        /// The save homepage template already exist.
        /// </value>
        public static SaveHomepageTemplateResponse SaveHomepageTemplateGroupAlreadyExist
        {
            get
            {
                var response = new SaveHomepageTemplateResponse
                {
                    Status = ResponseStatus.AlreadyExist,
                    HomepageTemplateId = 11,
                    AlreadyAddedUserAndDepartmentList = new List<string> { "Admin", "LI" }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the save homepage template already exist.
        /// </summary>
        /// <value>
        /// The save homepage template already exist.
        /// </value>
        public static SaveHomepageTemplateResponse SaveHomepageTemplateAlreadyExist
        {
            get
            {
                var response = new SaveHomepageTemplateResponse
                {
                    Status = ResponseStatus.AlreadyExist,
                    HomepageTemplateId = 11,
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the save homepage template response success already exist.
        /// </summary>
        /// <value>
        /// The save homepage template response success already exist.
        /// </value>
        public static SaveHomepageTemplateResponse SaveHomepageTemplateResponseSuccessAlreadyExist
        {
            get
            {
                var response = new SaveHomepageTemplateResponse
                {
                    Status = ResponseStatus.PersonalHomepageTemplateAlreadyExist
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the add awareness to homepage template response with maximum limit reached.
        /// </summary>
        /// <value>
        /// The add awareness to homepage template response with maximum limit reached.
        /// </value>
        public static AddAwarenessToHomepageTemplateResponse AddAwarenessToHomepageTemplateResponseWithMaximumLimitReached
        {
            get
            {
                var response = new AddAwarenessToHomepageTemplateResponse
                {
                    Status = ResponseStatus.MaxLimitReached
                };
                return response;
            }
        }


        /// <summary>
        /// Gets the add awareness to homepage template response.
        /// </summary>
        /// <value>
        /// The add awareness to homepage template response.
        /// </value>
        public static AddAwarenessToHomepageTemplateResponse AddAwarenessToHomepageTemplateResponse
        {
            get
            {
                var response = new AddAwarenessToHomepageTemplateResponse
                {
                    Status = ResponseStatus.Success
                };
                response.AddToHomepageTemplateAwarenessListResponse.AddRange(AddToHomepageTemplateAwarenessListResponse);
                return response;
            }
        }


        /// <summary>
        /// Gets the template sharing data.
        /// </summary>
        /// <value>
        /// The template sharing data.
        /// </value>
        public static ICollection<TemplateSharingData> TemplateSharingData
        {
            get
            {
                var list = new List<TemplateSharingData>();
                {
                    var data = new TemplateSharingData
                    {
                        Department = "LI",
                        ItemType = "Department"
                    };
                    list.Add(data);
                    data = new TemplateSharingData
                    {
                        Department = "Admin",
                        ItemType = "Department"
                    };
                    list.Add(data);
                }
                return list;
            }
        }

        /// <summary>
        /// Gets the add to homepage template awareness list response.
        /// </summary>
        /// <value>
        /// The add to homepage template awareness list response.
        /// </value>
        public static ICollection<AddToHomepageTemplateAwarenessListResponse> AddToHomepageTemplateAwarenessListResponse
        {
            get
            {
                var awarenessList = new List<AddToHomepageTemplateAwarenessListResponse>();
                {
                    var awareness = new AddToHomepageTemplateAwarenessListResponse
                    {
                        Id = 1,
                        AwarenessType = "ALERT",
                        Name = "Weekly edition",
                    };
                    awarenessList.Add(awareness);
                    awareness = new AddToHomepageTemplateAwarenessListResponse
                    {
                        Id = 2,
                        AwarenessType = "ALERT",
                        Name = "Daily edition",
                    };
                    awarenessList.Add(awareness);
                }
                return awarenessList;
            }
        }

        /// <summary>
        /// Gets the homepage template dossier list response data.
        /// </summary>
        /// <value>
        /// The homepage template dossier list response data.
        /// </value>
        public static ICollection<HomepageTemplateSourceListResponse> HomepageTemplateSourceListResponse
        {
            get
            {
                var sources = new List<HomepageTemplateSourceListResponse>();
                {
                    var source = new HomepageTemplateSourceListResponse
                    {
                        TitleId = 11,
                        SourceName = "AB"
                    };
                    sources.Add(source);
                    source = new HomepageTemplateSourceListResponse
                    {
                        TitleId = 12,
                        SourceName = "PDF"
                    };
                    sources.Add(source);
                }
                return sources;
            }
        }
        /// <summary>
        /// Gets the homepage template dossier list response data.
        /// </summary>
        /// <value>
        /// The homepage template dossier list response data.
        /// </value>
        public static ICollection<HomepageTemplateDossierListResponse> HomepageTemplateDossierListResponseData
        {
            get
            {
                var dossiers = new List<HomepageTemplateDossierListResponse>();
                {
                    var dossier = new HomepageTemplateDossierListResponse
                    {
                        DossierId = 1240,
                        DossierDocId = null,
                        HomepageTemplateDossierId = 1,
                        Name = "test",
                    };
                    dossiers.Add(dossier);
                    dossier = new HomepageTemplateDossierListResponse
                    {
                        DossierId = 1241,
                        DossierDocId = 52148,
                        HomepageTemplateDossierId = 1,
                        Name = "2.b",
                    };
                    dossiers.Add(dossier);
                }
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the homepage template dossier list response data.
        /// </summary>
        /// <value>
        /// The homepage template dossier list response data.
        /// </value>
        public static ICollection<HomepageTemplateAwarenessListResponse> HomepageTemplateAwarenessListResponseData
        {
            get
            {
                var awarenessList = new List<HomepageTemplateAwarenessListResponse>();
                {
                    var awareness = new HomepageTemplateAwarenessListResponse
                    {
                        AwarenessId = 1,
                        AwarenessName = "Daily edition",
                        HomepageTemplateId = 15,
                        AwarenessType = "ALERT",
                        HomepageTemplateAwarenessId = 11
                    };
                    awarenessList.Add(awareness);
                    awareness = new HomepageTemplateAwarenessListResponse
                    {
                        AwarenessId = 2,
                        AwarenessName = "Weekly edition",
                        HomepageTemplateId = 15,
                        AwarenessType = "ALERT",
                        HomepageTemplateAwarenessId = 12
                    };
                    awarenessList.Add(awareness);
                }
                return awarenessList;
            }
        }


        /// <summary>
        /// Gets the homepage template response.
        /// </summary>
        /// <value>
        /// The homepage template response.
        /// </value>
        public static ICollection<HomepageTemplateResponse> HomepageTemplateResponse
        {
            get
            {
                var list = new List<HomepageTemplateResponse>();
                var template = new HomepageTemplateResponse
                {
                    Id = 1,
                    SharingType = SharingTypes.Company,
                    TemplateName = "Company Template"
                };
                list.Add(template);
                template = new HomepageTemplateResponse
                {
                    Id = 1,
                    SharingType = SharingTypes.Private,
                    TemplateName = "Private Template"
                };
                list.Add(template);
                return list;
            }
        }

        /// <summary>
        /// Gets the homepage template response data.
        /// </summary>
        /// <value>
        /// The homepage template response data.
        /// </value>
        public static HomepageTemplateResponse HomepageTemplateResponseData
        {
            get
            {
                var template = new HomepageTemplateResponse
                {
                    Id = 1,
                    SharingType = SharingTypes.Company,
                    TemplateName = "Company Template"
                };
                return template;
            }
        }

        /// <summary>
        /// Gets the homepage template response invalid.
        /// </summary>
        /// <value>
        /// The homepage template response invalid.
        /// </value>
        public static HomepageTemplateResponse HomepageTemplateResponseInvalid
        {
            get
            {
                var template = new HomepageTemplateResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return template;
            }
        }

        /// <summary>
        /// Gets the add dossier to homepage template response.
        /// </summary>
        /// <value>
        /// The add dossier to homepage template response.
        /// </value>
        public static AddDossierToHomepageResponse AddDossierToHomepageResponse
        {
            get
            {
                var response = new AddDossierToHomepageResponse
                {
                    Status = ResponseStatus.Success
                };
                response.AddToHomepageDossierListResponse.AddRange(AddToHomepageDossierListResponse);
                return response;
            }
        }

        /// <summary>
        /// Gets the add to homepage template dossier list response.
        /// </summary>
        /// <value>
        /// The add to homepage template dossier list response.
        /// </value>
        public static ICollection<AddToHomepageDossierListResponse> AddToHomepageDossierListResponse
        {
            get
            {
                var dossiers = new List<AddToHomepageDossierListResponse>();
                {
                    var dossier = new AddToHomepageDossierListResponse
                    {
                        DossierId = 1240,
                        DossierDocId = null,
                        Name = "test",
                    };
                    dossiers.Add(dossier);
                    dossier = new AddToHomepageDossierListResponse
                    {
                        DossierId = 1241,
                        DossierDocId = 52148,
                        Name = "2.b",
                    };
                    dossiers.Add(dossier);
                }
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the add dossier to homepage template response with no dossier.
        /// </summary>
        /// <value>
        /// The add dossier to homepage template response with no dossier.
        /// </value>
        public static AddDossierToHomepageResponse AddDossierToHomepageResponseWithNoDossier
        {
            get
            {
                var response = new AddDossierToHomepageResponse
                {
                    Status = ResponseStatus.Success
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the add dossier to homepage template response with maximum limit reached.
        /// </summary>
        /// <value>
        /// The add dossier to homepage template response with maximum limit reached.
        /// </value>
        public static AddDossierToHomepageResponse AddDossierToHomepageResponseWithMaximumLimitReached
        {
            get
            {
                var response = new AddDossierToHomepageResponse
                {
                    Status = ResponseStatus.MaxLimitReached
                };
                return response;
            }
        }


        #endregion

        #region Method

        /// <summary>
        /// Scenario: Test get home page template dossier list when no dossier added yet
        /// Expectation: Method should return false in status
        /// </summary>
        [TestMethod]
        public void GetHomepageDossierListForNullResponseTest()
        {
            // Arrange
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.GetHomepageTemplateDossierList(null)).Return(null).IgnoreArguments();
            const int homepageTemplateId = 1;

            // Act
            var actual = _target.GetHomepageTemplateDossierList(homepageTemplateId, 1);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test get home page template dossier list action 
        /// Expectation: dossier list should not be null.
        /// </summary>
        [TestMethod]
        public void GetHomepageDossierListTest()
        {
            // Arrange
            var response = HomepageTemplateDossierListResponseData;
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.GetHomepageTemplateDossierList(null)).Return(response.ToList()).IgnoreArguments();
            const int homepageTemplateId = 1;

            // Act
            var actual = _target.GetHomepageTemplateDossierList(homepageTemplateId, 1);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var dossier = jsonToken.GetObject<List<HomepageTemplateDossierListResponse>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.IsNotNull(dossier, "dossier List should not be null");
            Assert.AreEqual(dossier.Count, response.Count, "Invalid count");
            Assert.AreEqual(dossier[0].DossierId, response.ElementAt(0).DossierId, "Invalid Id");
            Assert.AreEqual(dossier[0].DossierDocId, response.ElementAt(0).DossierDocId, "Invalid DossierDocId");
            Assert.AreEqual(dossier[0].HomepageTemplateDossierId, response.ElementAt(0).HomepageTemplateDossierId, "Invalid HomepageTemplateDossierId");
            Assert.AreEqual(dossier[0].Name, response.ElementAt(0).Name, "Invalid Name");
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page template .
        /// Expectation: Actual values should return success, pageRefresh as true and selfRedirect value as false.
        /// </summary>
        [TestMethod]
        public void AddDossierOnHomepageTemplateTest()
        {
            // Arrange
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.AddHomepageTemplateDossier(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var request = new AddHomepageTemplateDossierRequest
            {
                HomepageTemplateId = 1,
                DossierId = 1576,
                SubDossierDocumentId = 45479,
            };

            // Act
            var actual = _target.AddDossierOnHomepageTemplate(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(true, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Request to add dossier on homepage template when already maximum allowed dossiers added
        /// Expectation: Partial view should display maximum limit to add dossier on homepage reached.
        /// </summary>
        [TestMethod]
        public void AddDossierOnHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.AddHomepageTemplateDossier(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var request = new AddHomepageTemplateDossierRequest
            {
                HomepageTemplateId = 1,
                DossierId = 1576,
            };

            // Act
            var actual = _target.AddDossierOnHomepageTemplate(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var viewModel = actual.GetObject<AddDossierOnPersonalHomepageViewModel>("response");
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomepageMaximumLimitForDossierReachedMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Request to add dossier on homepage template when dossier already added
        /// Expectation: Partial view should display dossier already added message
        /// </summary>
        [TestMethod]
        public void AddDossierOnHomepageWhenDossierAlreadyExistTest()
        {
            // Arrange
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.AddHomepageTemplateDossier(null)).Return(ResponseStatus.AlreadyExist).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var request = new AddHomepageTemplateDossierRequest
            {
                HomepageTemplateId = 1,
                DossierId = 1576,
            };

            // Act
            var actual = _target.AddDossierOnHomepageTemplate(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var viewModel = actual.GetObject<AddDossierOnPersonalHomepageViewModel>("response");
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomepageTemplateDossierAlreadyAdded, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Request to add dossier on homepage template when user has no access to add selected dossier
        /// Expectation: Test method should return bad request status code. 
        /// </summary>
        [TestMethod]
        public void AddDossierOnHomepageWhenUserHasNoAccessToAddSelectedDossierTest()
        {
            // Arrange
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.AddHomepageTemplateDossier(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var request = new AddHomepageTemplateDossierRequest
            {
                HomepageTemplateId = 1,
                DossierId = 1576,
                SubDossierDocumentId = 45479,
            };

            // Act
            var actual = _target.AddDossierOnHomepageTemplate(request) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Request to get dossier list to add on home page template.
        /// Expectation: Dossier list should not be empty 
        /// </summary>
        [TestMethod]
        public void LoadAddDossierOnPersonalHomepageTemplateTest()
        {
            // Arrange
            var response = AddDossierToHomepageResponse;
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.GetAddToHomepageTemplateDossierList(null)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserRoles = TestData.UserRoles;
            const int homepageTemplateId = 1;

            //Act
            var actual = _target.LoadAddDossierOnPersonalHomepageTemplate(homepageTemplateId, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddDossierOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(response.AddToHomepageDossierListResponse.Count, viewModel.DossierInfo.Count);
            Assert.AreEqual(response.AddToHomepageDossierListResponse.ElementAt(0).Name, viewModel.DossierInfo.ElementAt(0).Name);
            Assert.AreEqual(response.AddToHomepageDossierListResponse.ElementAt(0).DossierDocId, viewModel.DossierInfo.ElementAt(0).DossierDocId);
            Assert.AreEqual(response.AddToHomepageDossierListResponse.ElementAt(0).DossierId, viewModel.DossierInfo.ElementAt(0).DossierId);
        }

        /// <summary>
        /// Scenario: Request to get dossier list to add on home page template when no dossier is available to add.
        /// Expectation: Add dossier to homepage light box display with no dossier found message
        /// </summary>
        [TestMethod]
        public void LoadAddDossierOnPersonalHomepageTemplateWhenNoDossierAvailableToAddTest()
        {
            // Arrange
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.GetAddToHomepageTemplateDossierList(null)).Return(AddDossierToHomepageResponseWithNoDossier).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int homepageTemplateId = 1;
            SessionManager.UserRoles = TestData.UserRoles;

            //Act
            var actual = _target.LoadAddDossierOnPersonalHomepageTemplate(homepageTemplateId, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddDossierOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(viewModel.FrontEndActionMessageViewModel.Message, TextResources.HomepageNoDossierFoundMessage);
        }

        /// <summary>
        /// Scenario: Request to get dossier list to add on home page template when no user id and company id are set
        /// Expectation: status should be false
        /// </summary>
        [TestMethod]
        public void LoadAddDossierOnPersonalHomepageTemplateWhenNoUserIdAndCompanyIdSetTest()
        {
            //Arrange 
            const int homepageTemplateId = 1;

            //Act
            var actual = _target.LoadAddDossierOnPersonalHomepageTemplate(homepageTemplateId, null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Request to get dossier list to add on home page template when maximum dossiers already added.
        /// Expectation: Add dossier to homepage light box display with no maximum dossiers limit message
        /// </summary>
        [TestMethod]
        public void LoadAddDossierOnPersonalHomepageTemplateWhenMaximumLimitReachedTest()
        {
            // Arrange
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.GetAddToHomepageTemplateDossierList(null)).Return(AddDossierToHomepageResponseWithMaximumLimitReached).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int homepageTemplateId = 1;
            SessionManager.UserRoles = TestData.UserRoles;

            //Act
            var actual = _target.LoadAddDossierOnPersonalHomepageTemplate(homepageTemplateId, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as MaxLimitReachOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(viewModel.FrontEndActionMessageViewModel.Message, TextResources.HomepageMaximumLimitReachedMessage);
        }

        /// <summary>
        /// Scenario: Request to delete dossier from home page template 
        /// Expectation: status should be true
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateDossierTest()
        {
            // Arrange
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.DeleteHomepageTemplateDossier(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var request = new DeleteHomepageTemplateDossierRequest { DossierId = 1, HomepageTemplateDossierId = 11 };

            //Act
            var actual = _target.DeleteHomepageTemplateDossier(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Request to delete home page template dossier when user does not have access to pass dossier 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateDossierForNoAccessTest()
        {
            // Arrange
            MockHomepageTemplateDossierServiceProxy.Expect(x => x.DeleteHomepageTemplateDossier(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            var request = new DeleteHomepageTemplateDossierRequest { DossierId = 1, HomepageTemplateDossierId = 11 };

            //Act
            var actual = _target.DeleteHomepageTemplateDossier(request) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Request to home page template page
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            const bool isCompanyAdmin = false;
            MockCompanyManagementServiceProxy.Expect(x => x.IsCompanyExist(1)).Return(true).IgnoreArguments();

            // Act
            var actual = _target.Index(1) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as HomepageTemplateViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(isCompanyAdmin, viewModel.IsCompanyAdmin);
        }

        /// <summary>
        /// Scenario: Request to home page template page with admin login and company id not set
        /// Expectation: Test method should return bad request status code. 
        /// </summary>
        [TestMethod]
        public void IndexWithEmptyCompanyIdAndAdminLogOnTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;

            // Act
            var actual = _target.Index(null) as HttpStatusCodeResult;

            // Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Request to home page template page with admin login and company id not set
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void IndexForCompanyUserTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.CompanyAdminUserRoles;
            const bool isCompanyAdmin = true;

            // Act
            var actual = _target.Index(null) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as HomepageTemplateViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(isCompanyAdmin, viewModel.IsCompanyAdmin);
        }

        /// <summary>
        /// Scenario: Request to home page template page with admin login and company id not set
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void IndexForInvalidCompanyTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            MockCompanyManagementServiceProxy.Expect(x => x.IsCompanyExist(1)).Return(false).IgnoreArguments();

            // Act
            var actual = _target.Index(1) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Request to get template list .
        /// Expectation: template list should not be empty 
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateListTest()
        {
            // Arrange
            var response = HomepageTemplateResponse;
            MockHomepageTemplateServiceProxy.Expect(x => x.GetHomepageTemplateList(1)).Return(response.ToList()).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.GetHomepageTemplateList(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var templateList = jsonToken.GetObject<List<HomepageTemplateResponse>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.IsNotNull(templateList, "template List should not be null");
            Assert.AreEqual(response.Count, templateList.Count, "Invalid count");
        }

        /// <summary>
        /// Scenario: Request to get template list when no template is yet created for particular company .
        /// Expectation: template list should be empty and status should be false
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateEmptyListTest()
        {
            // Arrange
            MockHomepageTemplateServiceProxy.Expect(x => x.GetHomepageTemplateList(1)).Return(null).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.GetHomepageTemplateList(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Request to delete home page template 
        /// Expectation: status should be true
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateTest()
        {
            // Arrange
            MockHomepageTemplateServiceProxy.Expect(x => x.DeleteHomepageTemplate(null)).Return(ResponseStatus.Success).IgnoreArguments();
            const int homepageTemplateId = 1;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.DeleteHomepageTemplate(homepageTemplateId, null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Request to delete home page template when user does not have access to pass template
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateForNoAccessTest()
        {
            // Arrange
            MockHomepageTemplateServiceProxy.Expect(x => x.DeleteHomepageTemplate(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            const int homepageTemplateId = 1;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.DeleteHomepageTemplate(homepageTemplateId, null) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Request to add awareness on personal home page template .
        /// Expectation: Actual values should return success, pageRefresh as true and selfRedirect value as false.
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnHomepageTemplateTest()
        {
            // Arrange
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.AddHomepageTemplateAwareness(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var model = new AddHomepageTemplateAwarenessRequest
            {
                HomepageTemplateId = 1,
                AwarenessType = "ALERT",
                AwarenessId = 1576,
            };

            // Act
            var actual = _target.AddAwarenessOnHomepageTemplate(model) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Request to add awareness on personal home page template when user does not have access to awareness .
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnHomepageTemplateForNoAccessTest()
        {
            // Arrange
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.AddHomepageTemplateAwareness(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var model = new AddHomepageTemplateAwarenessRequest
            {
                HomepageTemplateId = 1,
                AwarenessType = "ALERT",
                AwarenessId = 1576,
            };

            // Act
            var actual = _target.AddAwarenessOnHomepageTemplate(model) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Request to add awareness on homepage template when already maximum allowed awareness added
        /// Expectation: Partial view should display maximum limit to add awareness on homepage reached.
        /// </summary>
        [TestMethod]
        public void AddAwarenessOnHomepageTemplateWithMaxLimitReachedStatusTest()
        {
            // Arrange
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.AddHomepageTemplateAwareness(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var model = new AddHomepageTemplateAwarenessRequest
            {
                HomepageTemplateId = 1,
                AwarenessType = "ALERT",
                AwarenessId = 1576,
            };

            // Act
            var actual = _target.AddAwarenessOnHomepageTemplate(model) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var message = actual.GetObject<string>("response");
            Assert.IsNotNull(message);
            Assert.AreEqual(TextResources.PersonalHomepageMaximumLimitForAwarenessReachedMessage, message);
        }

        /// <summary>
        /// Scenario: Request to get awareness list to add on home page template.
        /// Expectation: awareness list should not be empty
        /// </summary>
        [TestMethod]
        public void LoadAddAwarenessOnPersonalHomepageTemplateTest()
        {
            // Arrange
            var expectedResponse = AddAwarenessToHomepageTemplateResponse;
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.GetAddToHomepageTemplateAwarenessList(null)).Return(expectedResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int homepageTemplateId = 1;
            SessionManager.UserRoles = TestData.UserRoles;

            //Act
            var actual = _target.LoadAddAwarenessOnPersonalHomepageTemplate(homepageTemplateId, null, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as List<AddAwarenessOnPersonalHomepageViewModel>;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(expectedResponse.AddToHomepageTemplateAwarenessListResponse.Count, viewModel.Count);
        }

        /// <summary>
        /// Scenario: Request to get awareness list to add on home page template when maximum awareness already added.
        /// Expectation: Add awareness to homepage light box display with no maximum awareness limit message
        /// </summary>
        [TestMethod]
        public void LoadAddAwarenessOnPersonalHomepageTemplateWhenMaximumLimitReachedTest()
        {
            // Arrange
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.GetAddToHomepageTemplateAwarenessList(null)).Return(AddAwarenessToHomepageTemplateResponseWithMaximumLimitReached).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserRoles = TestData.UserRoles;
            const int homepageTemplateId = 1;

            //Act
            var actual = _target.LoadAddAwarenessOnPersonalHomepageTemplate(homepageTemplateId, null, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as MaxLimitReachOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(viewModel.FrontEndActionMessageViewModel.Message, TextResources.HomepageMaximumLimitReachedMessage);
        }

        /// <summary>
        /// Scenario: Request to get awareness list to add on home page template when no item available.
        /// Expectation: status should be false
        /// </summary>
        [TestMethod]
        public void LoadAddAwarenessOnPersonalHomepageTemplateWhenNoAwarenessItemAvailableTest()
        {
            // Arrange
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.GetAddToHomepageTemplateAwarenessList(null)).Return(null).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserRoles = TestData.UserRoles;
            const int homepageTemplateId = 1;

            //Act
            var actual = _target.LoadAddAwarenessOnPersonalHomepageTemplate(homepageTemplateId, null, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as List<AddAwarenessOnPersonalHomepageViewModel>;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(0, viewModel.Count);
        }

        /// <summary>
        /// Scenario: Request to get awareness list to add on home page template when no user id and company id are set
        /// Expectation: status should be false
        /// </summary>
        [TestMethod]
        public void LoadAddAwarenessOnPersonalHomepageTemplateWhenNoUserIdAndCompanyIdSetTest()
        {
            //Arrange 
            const int homepageTemplateId = 1;

            //Act
            var actual = _target.LoadAddAwarenessOnPersonalHomepageTemplate(homepageTemplateId, null, null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Request to delete awareness from home page template 
        /// Expectation: status should be true
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateAwarenessTest()
        {
            // Arrange
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.DeleteHomepageTemplateAwareness(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var request = new DeleteHomepageTemplateAwarenessRequest { AwarenessId = 1, HomepageTemplateAwarenessId = 11, AwarenessType = "ALERT" };

            //Act
            var actual = _target.DeleteHomepageTemplateAwareness(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Request to delete home page template awareness when user does not have access to pass awareness 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateAwarenessForNoAccessTest()
        {
            // Arrange
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.DeleteHomepageTemplateAwareness(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var request = new DeleteHomepageTemplateAwarenessRequest { AwarenessId = 1, HomepageTemplateAwarenessId = 11, AwarenessType = "ALERT" };

            //Act
            var actual = _target.DeleteHomepageTemplateAwareness(request) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }


        /// <summary>
        /// Scenario: Test get home page template awareness list when no awareness added yet
        /// Expectation: Method should return false in status
        /// </summary>
        [TestMethod]
        public void GetHomepageAwarenessListForNullResponseTest()
        {
            // Arrange
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.GetHomepageTemplateAwarenessList(null)).Return(null).IgnoreArguments();
            const int homepageTemplateId = 1;

            // Act
            var actual = _target.GetHomepageTemplateAwarenessList(homepageTemplateId, 1);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test get home page template awareness list action 
        /// Expectation: awareness list should not be null.
        /// </summary>
        [TestMethod]
        public void GetHomepageAwarenessListTest()
        {
            // Arrange
            var response = HomepageTemplateAwarenessListResponseData;
            MockHomepageTemplateAwarenessServiceProxy.Expect(x => x.GetHomepageTemplateAwarenessList(null)).Return(response.ToList()).IgnoreArguments();
            const int homepageTemplateId = 1;

            // Act
            var actual = _target.GetHomepageTemplateAwarenessList(homepageTemplateId, 1);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var awareness = jsonToken.GetObject<List<HomepageTemplateAwarenessListResponse>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.IsNotNull(awareness, "awareness List should not be null");
            Assert.AreEqual(awareness.Count, response.Count, "Invalid count");
            Assert.AreEqual(awareness[0].AwarenessId, response.ElementAt(0).AwarenessId, "Invalid AwarenessId");
            Assert.AreEqual(awareness[0].AwarenessName, response.ElementAt(0).AwarenessName, "Invalid AwarenessName");
            Assert.AreEqual(awareness[0].AwarenessType, response.ElementAt(0).AwarenessType, "Invalid AwarenessType");
            Assert.AreEqual(awareness[0].HomepageTemplateAwarenessId, response.ElementAt(0).HomepageTemplateAwarenessId, "Invalid HomepageTemplateAwarenessId");
        }

        /// <summary>
        /// Scenario: Request to delete source from home page template 
        /// Expectation: status should be true
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateSourceTest()
        {
            // Arrange
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.DeleteHomepageTemplateSource(null)).IgnoreArguments();
            const int homepageTemplateSourceId = 0;
            const int titleId = 1;
            const int siteId = 1;

            //Act
            var actual = _target.DeleteHomepageTemplateSource(homepageTemplateSourceId, titleId, siteId, 1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Request to get source list to add on home page template when maximum source already added.
        /// Expectation: Add source to homepage light box display with no maximum source limit message
        /// </summary>
        [TestMethod]
        public void LoadAddSourceOnPersonalHomepageTemplateWhenMaximumLimitReachedTest()
        {
            // Arrange
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.CheckMaxLimitReachedToAddSourceOnPersonalHomepageTemplate(0)).Return(true).IgnoreArguments();
            const int homepageTemplateId = 1;

            //Act
            var actual = _target.LoadSourceOnPersonalHomepageTemplate(homepageTemplateId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as MaxLimitReachOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(viewModel.FrontEndActionMessageViewModel.Message, TextResources.HomepageMaximumLimitReachedMessage);
        }

        /// <summary>
        /// Scenario: Request to get source list to add on home page template
        /// Expectation: It should return view for source options
        /// </summary>
        [TestMethod]
        public void LoadAddSourceOnPersonalHomepageTemplateTest()
        {
            // Arrange
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.CheckMaxLimitReachedToAddSourceOnPersonalHomepageTemplate(0)).Return(false).IgnoreArguments();
            const int homepageTemplateId = 1;

            //Act
            var actual = _target.LoadSourceOnPersonalHomepageTemplate(homepageTemplateId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
        }

        /// <summary>
        /// Scenario: Request to get source list to add on home page template when back button clicked 
        /// Expectation: It should return view for source options
        /// </summary>
        [TestMethod]
        public void BackToSourceOnPersonalHomepageTemplateTest()
        {
            // Arrange
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.CheckMaxLimitReachedToAddSourceOnPersonalHomepageTemplate(0)).Return(false).IgnoreArguments();
            const int homepageTemplateId = 1;

            //Act
            var actual = _target.BackToSourceOnPersonalHomepageTemplate(homepageTemplateId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
        }

        /// <summary>
        /// Scenario: Request to get source list to add on home page template when back button clicked and maximum source already added.
        /// Expectation: Add source to homepage light box display with no maximum source limit message
        /// </summary>
        [TestMethod]
        public void BackToSourceOnPersonalHomepageTemplateWhenMaximumLimitReachedTest()
        {
            // Arrange
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.CheckMaxLimitReachedToAddSourceOnPersonalHomepageTemplate(0)).Return(true).IgnoreArguments();
            const int homepageTemplateId = 1;

            //Act
            var actual = _target.BackToSourceOnPersonalHomepageTemplate(homepageTemplateId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as MaxLimitReachOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(viewModel.FrontEndActionMessageViewModel.Message, TextResources.HomepageMaximumLimitReachedMessage);
        }


        /// <summary>
        /// Scenario: Request to add source on personal home page template .
        /// Expectation: Actual values should return success.
        /// </summary>
        [TestMethod]
        public void AddSourceOnHomepageTemplateTest()
        {
            // Arrange
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.AddHomepageTemplateSource(null)).Return(ResponseStatus.Success).IgnoreArguments();
            const int homepageTemplateId = 1;
            const int titleId = 1;
            const int siteId = 1;

            // Act
            var actual = _target.AddSourceOnHomepageTemplate(homepageTemplateId, titleId, siteId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Request to add source on homepage template when already maximum allowed source added
        /// Expectation: Partial view should display maximum limit to add source on homepage reached.
        /// </summary>
        [TestMethod]
        public void AddSourceOnHomepageWithMaxLimitReachedStatusTest()
        {
            // Arrange
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.AddHomepageTemplateSource(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            const int homepageTemplateId = 1;
            const int titleId = 1;
            const int siteId = 1;

            // Act
            var actual = _target.AddSourceOnHomepageTemplate(homepageTemplateId, titleId, siteId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var viewModel = actual.GetObject<AddSourceOnPersonalHomepageViewModel>("response");
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomepageMaximumLimitForSourceReachedMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Request to add source on personal home page template when selected source already added .
        /// Expectation: Partial view should display source already added.
        /// </summary>
        [TestMethod]
        public void AddSourceOnHomepageTemplateForSourceAlreadyExistTest()
        {
            // Arrange
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.AddHomepageTemplateSource(null)).Return(ResponseStatus.SourceAlreadyExist).IgnoreArguments();
            const int homepageTemplateId = 1;
            const int titleId = 11;
            const int siteId = 1;

            // Act
            var actual = _target.AddSourceOnHomepageTemplate(homepageTemplateId, titleId, siteId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            var viewModel = actual.GetObject<AddSourceOnPersonalHomepageViewModel>("response");
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomepageSourceAlreadyAddedMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test get home page template source list when no source added yet
        /// Expectation: Method should return false in status
        /// </summary>
        [TestMethod]
        public void GetHomepageSourceListForNoResponseTest()
        {
            // Arrange
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.GetHomepageTemplateSourceList(null)).Return(null).IgnoreArguments();
            var jsonToken = GetHomepageSourceListCommonTest();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test get home page template source list action 
        /// Expectation: source list should not be null.
        /// </summary>
        [TestMethod]
        public void GetHomepageSourceListTest()
        {
            var response = HomepageTemplateSourceListResponse;
            MockHomepageTemplateSourceServiceProxy.Expect(x => x.GetHomepageTemplateSourceList(null)).Return(response.ToList()).IgnoreArguments();
            var jsonToken = GetHomepageSourceListCommonTest();
            var source = jsonToken.GetObject<List<HomepageTemplateSourceListResponse>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.IsNotNull(source, "source List should not be null");
            Assert.AreEqual(source.Count, response.Count, "Invalid count");
            Assert.AreEqual(source[0].TitleId, response.ElementAt(0).TitleId, "Invalid Id");
            Assert.AreEqual(source[0].SourceName, response.ElementAt(0).SourceName, "Invalid SourceName");

        }

        /// <summary>
        /// Scenario: Request to get the selected Source data by search text.
        /// Expectation: Source light box will display with entered search text related source
        /// </summary>
        [TestMethod]
        public void GetSelectedSourceDataBySearchTextTest()
        {
            // Arrange
            var response = TestData.SourceResponseModel;
            MockSearchSourceServiceProxy.Expect(x => x.GetSources(null)).Return(response).IgnoreArguments();
            const string searchText = "recht";
            const int siteId = 1;
            ArrangeSourceSessionData();

            //Act
            var actual = _target.GetSelectedSourceDataBySearchText(searchText, siteId, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(searchText, viewModel.SearchText);
        }

        /// <summary>
        /// Scenario: Request to get the selected Source type data
        /// Expectation: Source lightbox will display group values 
        /// </summary>
        [TestMethod]
        public void GetSelectedSourceTypeDataTest()
        {
            // Arrange
            var response = TestData.SourceCategoryResponseForLawArea;
            var mockViewModel = TestData.AddSourceViewModelForOnlyLawAreaDisplayMode;
            MockLawAreaServiceProxy.Expect(x => x.GetLawAreas(null)).Return(response).IgnoreArguments();
            var displayMode = SourceSelectionDisplayMode.OnlyLawArea;
            const int siteId = 1;
            ArrangeSourceSessionData();
            //Act
            var actual = _target.GetSelectedSourceTypeData(displayMode, siteId, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSourceOnPersonalHomepageViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(false, viewModel.IsAllowSearchText);
            Assert.AreEqual(viewModel.DisplayMode, mockViewModel.DisplayMode);
        }


        /// <summary>
        /// Scenario: Request to get the selected Source data by group identifier and display mode test.
        /// Expectation: Source lightbox will display group values 
        /// </summary>
        [TestMethod]
        public void GetSelectedSourceDataByGroupIdAndDisplayModeTest()
        {
            // Arrange
            var response = TestData.SourceSelectionResponseModelForLawArea;
            MockSearchSourceServiceProxy.Expect(x => x.GetSources(null)).Return(response).IgnoreArguments();
            const string groupNavigation = "Algemeen";
            var displayMode = SourceSelectionDisplayMode.LawArea;
            const int siteId = 1;
            var request = new SourceDataRequest
            {
                SearchText = string.Empty,
                DisplayMode = displayMode,
                CallFrom = CommonConstants.HomepageTemplate,
                SiteId = siteId,
                GroupNavigationFilter = groupNavigation,
                CompanyId = 1
            };
            ArrangeSourceSessionData();

            //Act
            var actual = _target.GetSelectedSourceDataByGroupIdAndDisplayMode(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Request to apply templates 
        /// Expectation: status should be true
        /// </summary>
        [TestMethod]
        public void ApplyTemplateTest()
        {
            // Arrange
            MockHomepageTemplateServiceProxy.Expect(x => x.ApplyHomepageTemplateChanges(null)).Return(true).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.ApplyTemplate(1,1, HomepageTemplateScope.Item) as JsonResult;


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Request to get load share template list
        /// Expectation: It should return template data for selected template
        /// </summary>
        [TestMethod]
        public void LoadShareTemplateTest()
        {
            // Arrange
            var response = HomepageTemplateResponseData;
            MockHomepageTemplateServiceProxy.Expect(x => x.LoadSharedHomepageTemplate(0, 1)).Return(response).IgnoreArguments();
            const int homepageTemplateId = 1;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadShareTemplate(homepageTemplateId, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareTemplateViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(response.Id, viewModel.Id, "Invalid Id");
            Assert.AreEqual(response.SharingList.Count, viewModel.SharingList.Count, "Invalid SharingList");
            Assert.AreEqual(response.SharingType, viewModel.SharingType, "Invalid SharingType");
            Assert.AreEqual(response.TemplateName, viewModel.TemplateName, "Invalid TemplateName");
        }

        /// <summary>
        /// Scenario: Request to get load share template list when data is not available for selected template
        /// Expectation: It should return bad request
        /// </summary>
        [TestMethod]
        public void LoadShareTemplateForUnavailableDataTest()
        {
            // Arrange
            MockHomepageTemplateServiceProxy.Expect(x => x.LoadSharedHomepageTemplate(0, 1)).Return(HomepageTemplateResponseInvalid).IgnoreArguments();
            const int homepageTemplateId = 2;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadShareTemplate(homepageTemplateId, null) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Request to add template
        /// Expectation: It should return view to add template with default selection
        /// </summary>
        [TestMethod]
        public void AddTemplateTest()
        {
            // Arrange
            var expected = new ShareTemplateViewModel { SharingType = SharingTypes.Private };
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.LoadShareTemplate(null, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareTemplateViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(expected.SharingType, viewModel.SharingType, "Invalid Id");
        }

        /// <summary>
        /// Scenario: Request to save template
        /// Expectation: status should be true
        /// </summary>
        [TestMethod]
        public void SaveShareTemplateTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockHomepageTemplateServiceProxy.Expect(x => x.SaveHomepageTemplate(null)).Return(SaveHomepageTemplateResponseSuccess).IgnoreArguments();

            var model = new ShareTemplateViewModel
            {
                HomepageTemplateId = 1,
                SharingType = SharingTypes.Private,
                TemplateName = "Company Template"
            };
            //Act
            var actual = _target.SaveShareTemplate(model) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Request to save template when no user or department selected for group share
        /// Expectation: status should be true and saved with private type
        /// </summary>
        [TestMethod]
        public void SaveShareTemplateWhenNoUserForGroupShareTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockHomepageTemplateServiceProxy.Expect(x => x.SaveHomepageTemplate(null)).Return(SaveHomepageTemplateResponseSuccess).IgnoreArguments();

            var model = new ShareTemplateViewModel
            {
                HomepageTemplateId = 1,
                SharingType = SharingTypes.Group,
                TemplateName = "Group Template",
                CompanyId = 1
            };
            //Act
            var actual = _target.SaveShareTemplate(model) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Request to save template when template already exist for department
        /// Expectation: status should be false and message for already exist
        /// </summary>
        [TestMethod]
        public void SaveShareTemplateWhenGroupTemplateAlreadyExistTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            const string message = "Template is already applied to - Admin, LI";
            MockHomepageTemplateServiceProxy.Expect(x => x.SaveHomepageTemplate(null)).Return(SaveHomepageTemplateGroupAlreadyExist).IgnoreArguments();
            var model = new ShareTemplateViewModel
            {
                HomepageTemplateId = 1,
                SharingType = SharingTypes.Group,
                TemplateName = "Group Template",
                CompanyId = 1
            };
            model.SharingList.AddRange(TemplateSharingData);

            //Act
            var actual = _target.SaveShareTemplate(model) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(message, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Request to save template when template already exist for company
        /// Expectation: status should be false and message for already exist
        /// </summary>
        [TestMethod]
        public void SaveShareTemplateWhenCompanyTemplateAlreadyExistTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            var message = TextResources.HomepageTemplateCompanyTemplateAlreadyExist;
            MockHomepageTemplateServiceProxy.Expect(x => x.SaveHomepageTemplate(null)).Return(SaveHomepageTemplateAlreadyExist).IgnoreArguments();

            var model = new ShareTemplateViewModel
            {
                HomepageTemplateId = 1,
                SharingType = SharingTypes.Company,
                TemplateName = "Company Template",
                CompanyId = 1,
            };
            //Act
            var actual = _target.SaveShareTemplate(model) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(message, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Request to save template when template is invalid
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveShareInvalidTemplateTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockHomepageTemplateServiceProxy.Expect(x => x.SaveHomepageTemplate(null)).Return(SaveHomepageTemplateInvalid).IgnoreArguments();

            var model = new ShareTemplateViewModel
            {
                HomepageTemplateId = 1,
                SharingType = SharingTypes.Company,
                TemplateName = "Company Template",
                CompanyId = 1,
            };
            //Act
            var actual = _target.SaveShareTemplate(model) as HttpStatusCodeResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);

        }

        /// <summary>
        /// Scenario: Request to save template when no user or department selected for group share
        /// Expectation: status should be false
        /// </summary>
        [TestMethod]
        public void SaveShareTemplateForFailureCaseTest()
        {
            // Arrange
            MockHomepageTemplateServiceProxy.Expect(x => x.SaveHomepageTemplate(null)).Return(SaveHomepageTemplateResponseSuccessAlreadyExist).IgnoreArguments();
            SessionManager.CompanyId = TestUserData.CompanyId;
            var model = new ShareTemplateViewModel
            {
                HomepageTemplateId = 2,
                SharingType = SharingTypes.Group,
                TemplateName = "Group Template"
            };
            //Act
            var actual = _target.SaveShareTemplate(model) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Request to save template when no user or department selected for group share
        /// Expectation: status should be false
        /// </summary>
        [TestMethod]
        public void AutoCompleteUserDepartmentListTest()
        {
            // Arrange
            const string query = "IT";
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockHomepageTemplateServiceProxy.Expect(x => x.GetUserAndDepartmentAutoCompleteListForTemplate("", 0, 0)).Return(TestData.SharingAutoCompleteData).IgnoreArguments();

            //Act
            var actual = _target.AutoCompleteUserDepartmentList(query, null) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");

        }

        /// <summary>
        /// Gets the homepage source list common test.
        /// </summary>
        /// <returns>
        /// Returns j token
        /// </returns>
        private JToken GetHomepageSourceListCommonTest()
        {
            // Arrange
            const int homepageTemplateId = 1;

            // Act
            var actual = _target.GetHomepageTemplateSourceList(homepageTemplateId, 1);

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            return jsonToken;
        }

        /// <summary>
        /// Scenario: Test "Index" method for display company name 
        /// Expectation: Should Display company name 
        /// </summary>
        [TestMethod]
        public void IndexForCompanyNameTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            const string companyName = "test";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(1)).Return(companyName).IgnoreArguments();

            //Act
            var actual = _target.Index(SessionManager.CompanyId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result data should not be null");
            Assert.IsNotNull(actual.Model);
            var model = actual.Model as HomepageTemplateViewModel;
            Assert.AreEqual(companyName, model.CompanyName);
        }

        #endregion

        #region Common Function

        /// <summary>
        /// Arranges the source session data.
        /// </summary>
        private static void ArrangeSourceSessionData()
        {
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserRoles = TestData.UserRoles;
        }

        #endregion
    }
}
