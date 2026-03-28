using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template manager test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateManager _target;

        /// <summary>
        /// The homepage template repository mock
        /// </summary>
        private Mock<IHomepageTemplateRepository> _mockHomepageTemplateRepository;

        /// <summary>
        /// The mock homepage template widget position repository
        /// </summary>
        private Mock<IHomepageTemplateWidgetPositionRepository> _mockHomepageTemplateWidgetPositionRepository;

        /// <summary>
        /// The appuser repository mock
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageTemplateRepository = new Mock<IHomepageTemplateRepository>();
            _mockHomepageTemplateRepository.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockHomepageTemplateWidgetPositionRepository = new Mock<IHomepageTemplateWidgetPositionRepository>();
            _mockHomepageTemplateWidgetPositionRepository.SetupAllProperties();
            _target = new HomepageTemplateManager(SubSiteCode.LegalIntelligence, _mockHomepageTemplateRepository.Object, _mockAppUserRepository.Object, _mockHomepageTemplateWidgetPositionRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the homepage template dto list.
        /// </summary>
        /// <value>
        /// The homepage template dto list.
        /// </value>
        private static ICollection<HomepageTemplateDTO> HomepageTemplateDtoList
        {
            get
            {
                var homepageTemplateDtoResponse = new List<HomepageTemplateDTO>();
                var homepageTemplateDto = new HomepageTemplateDTO
                {
                    Id = 2,
                    TemplateName = "Test template 1",
                    SharingType = 2501,
                    CompanyId = 2
                };
                homepageTemplateDtoResponse.Add(homepageTemplateDto);
                homepageTemplateDto = new HomepageTemplateDTO
                {
                    Id = 3,
                    TemplateName = "Test template 2",
                    SharingType = 2502,
                    CompanyId = 2
                };
                homepageTemplateDtoResponse.Add(homepageTemplateDto);
                return homepageTemplateDtoResponse;
            }
        }

        /// <summary>
        /// Gets the homepage template dto.
        /// </summary>
        /// <value>
        /// The homepage template dto.
        /// </value>
        private static HomepageTemplateDTO HomepageTemplateDto
        {
            get
            {
                var homepageTemplateDto = new HomepageTemplateDTO
                {
                    Id = 2,
                    TemplateName = "Test template 1",
                    SharingType = 2501,
                    CompanyId = 2
                };
                return homepageTemplateDto;
            }
        }

        /// <summary>
        /// Gets the application user dto list.
        /// </summary>
        /// <value>
        /// The application user dto list.
        /// </value>
        private static List<AppUserDTO> AppUserDtoList
        {
            get
            {
                var responseData = new List<AppUserDTO>();
                var appuser = new AppUserDTO
                {
                    UserID = 1,
                    FullName = "User 1"
                };
                responseData.Add(appuser);
                appuser = new AppUserDTO
                {
                    UserID = 2,
                    FullName = "User 2"
                };
                responseData.Add(appuser);
                return responseData;
            }
        }

        /// <summary>
        /// Gets the department list.
        /// </summary>
        /// <value>
        /// The department list.
        /// </value>
        private static List<string> DepartmentList
        {
            get
            {
                var response = new List<string>
                    {
                        "IT",
                        "Admin",
                        DepartmentType.NoDepartmentv2
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage template response.
        /// </summary>
        /// <value>
        /// The homepage template response.
        /// </value>
        private static HomepageTemplateResponse HomepageTemplateResponse
        {
            get
            {
                var responseData = new HomepageTemplateResponse
                {
                    Id = 2,
                    TemplateName = "Test template 1",
                    SharingType = 2501,
                    Status = ResponseStatus.Success
                };
                responseData.SharingList.AddRange(TemplateSharingDataList);
                return responseData;
            }
        }

        /// <summary>
        /// Gets the template sharing data list.
        /// </summary>
        /// <value>
        /// The template sharing data list.
        /// </value>
        private static List<TemplateSharingData> TemplateSharingDataList
        {
            get
            {
                var responseData = new List<TemplateSharingData>();
                var templateSharingData = new TemplateSharingData
                {
                    UserId = 1,
                    UserName = "User 1",
                    ItemType = SharingTypeFilter.User
                };
                responseData.Add(templateSharingData);
                templateSharingData = new TemplateSharingData
                {
                    UserId = 2,
                    UserName = "User 2",
                    ItemType = SharingTypeFilter.User
                };
                responseData.Add(templateSharingData);
                templateSharingData = new TemplateSharingData
                {
                    ItemType = SharingTypeFilter.Department,
                    Department = "IT"
                };
                responseData.Add(templateSharingData);
                templateSharingData = new TemplateSharingData
                {
                    ItemType = SharingTypeFilter.Department,
                    Department = "Admin"
                };
                responseData.Add(templateSharingData);
                templateSharingData = new TemplateSharingData
                {
                    ItemType = SharingTypeFilter.Department,
                    Department = DepartmentType.NoDepartmentv2
                };
                responseData.Add(templateSharingData);
                return responseData;
            }
        }

        /// <summary>
        /// Gets the homepage template request.
        /// </summary>
        /// <value>
        /// The homepage template request.
        /// </value>
        private static HomepageTemplateRequest HomepageTemplateRequest
        {
            get
            {
                var homepageTemplateRequest = new HomepageTemplateRequest
                {
                    CompanyId = 2,
                    TemplateName = "Update Template1",
                    SharingType = 2502
                };
                homepageTemplateRequest.SharingList.AddRange(TemplateSharingDataList);
                return homepageTemplateRequest;
            }
        }

        /// <summary>
        /// Gets the save homepage template response.
        /// </summary>
        /// <value>
        /// The save homepage template response.
        /// </value>
        private static SaveHomepageTemplateResponse SaveHomepageTemplateResponse
        {
            get
            {
                var saveHomepageTemplateResponse = new SaveHomepageTemplateResponse
                {
                    HomepageTemplateId = 2,
                    Status = ResponseStatus.Success
                };
                return saveHomepageTemplateResponse;
            }
        }

        /// <summary>
        /// Gets the save homepage template response with template already exist.
        /// </summary>
        /// <value>
        /// The save homepage template response with template already exist.
        /// </value>
        private static SaveHomepageTemplateResponse SaveHomepageTemplateResponseWithTemplateAlreadyExist
        {
            get
            {
                var saveHomepageTemplateResponse = new SaveHomepageTemplateResponse
                {
                    HomepageTemplateId = 2,
                    Status = ResponseStatus.PersonalHomepageTemplateAlreadyExist
                };
                return saveHomepageTemplateResponse;
            }
        }

        /// <summary>
        /// Gets the allready added user identifier list.
        /// </summary>
        /// <value>
        /// The allready added user identifier list.
        /// </value>
        private static List<int> AllreadyAddedUserIdList
        {
            get
            {
                var response = new List<int>
                    {
                        1,
                        10
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the allready added department list.
        /// </summary>
        /// <value>
        /// The allready added department list.
        /// </value>
        private static List<string> AllreadyAddedDepartmentList
        {
            get
            {
                var response = new List<string>
                    {
                        "IT",
                        "Nintec"
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the edit homepage template request.
        /// </summary>
        /// <value>
        /// The edit homepage template request.
        /// </value>
        private static HomepageTemplateRequest EditHomepageTemplateRequest
        {
            get
            {
                var homepageTemplateRequest = new HomepageTemplateRequest
                {
                    CompanyId = 2,
                    HomepageTemplateId = 2,
                    TemplateName = "Update Template5",
                    SharingType = 2502
                };
                return homepageTemplateRequest;
            }
        }

        /// <summary>
        /// Gets the homepage template request with company sharing.
        /// </summary>
        /// <value>
        /// The homepage template request with company sharing.
        /// </value>
        private static HomepageTemplateRequest HomepageTemplateRequestWithCompanySharing
        {
            get
            {
                var homepageTemplateRequest = new HomepageTemplateRequest
                {
                    CompanyId = 2,
                    HomepageTemplateId = 2,
                    TemplateName = "Update Template5",
                    SharingType = 2504
                };
                return homepageTemplateRequest;
            }
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <value>
        /// The user details dataset.
        /// </value>
        public static DataSet UserDetailDataSet
        {
            get
            {
                var response = new DataSet("AppUser") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("UserDetails") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserID");
                selectedData.Columns.Add("FullName");
                selectedData.Rows.Add(1, "Test User 1");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the company details.
        /// </summary>
        /// <value>
        /// The company details dataset.
        /// </value>
        public static DataSet CompanyDetailDataSet
        {
            get
            {
                var response = new DataSet("CompanyMaster") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("CompanyDetails") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("DepartmentName");
                selectedData.Rows.Add("IT");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage template response with already exist message.
        /// </summary>
        /// <value>
        /// The homepage template response with already exist message.
        /// </value>
        private static SaveHomepageTemplateResponse HomepageTemplateResponseWithAlreadyExistMsg
        {
            get
            {
                var saveHomepageTemplateResponse = new SaveHomepageTemplateResponse
                {
                    AlreadyAddedUserAndDepartmentList = AlreadyAddedUserAndDepartmentList,
                    Status = ResponseStatus.AlreadyExist
                };
                return saveHomepageTemplateResponse;
            }
        }

        /// <summary>
        /// Gets the already added user and department list.
        /// </summary>
        /// <value>
        /// The already added user and department list.
        /// </value>
        private static List<string> AlreadyAddedUserAndDepartmentList
        {
            get
            {
                var response = new List<string>
                    {
                        "Test User 1",
                        "IT"
                    };
                return response;
            }
        }


        /// <summary>
        /// Gets the already added user list.
        /// </summary>
        /// <value>
        /// The already added user list.
        /// </value>
        public static DataSet AlreadyAddedAppUserList
        {
            get
            {
                var response = new DataSet("AppUser") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("UserDetails") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserID");
                selectedData.Columns.Add("FullName");
                selectedData.Rows.Add(3, "Test User 3");
                response.Tables.Add(selectedData);
                return response;
            }
        }


        /// <summary>
        /// Gets the already added department list.
        /// </summary>
        /// <value>
        /// The already added department list.
        /// </value>
        public static DataSet AlreadyAddedDepartmentList
        {
            get
            {
                var response = new DataSet("CompanyMaster") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("CompanyDetails") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("DepartmentName");
                selectedData.Rows.Add("HR");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: When user clicks on personal page admin link.
        /// Expectation: Templates which are added for selected company, it will load all templates
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateListTest()
        {
            //Arrange 
            var expectedData = HomepageTemplateDtoList;
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateListByCompanyId(It.IsAny<int>())).Returns(expectedData);
            const int companyId = 2;

            //Act
            var actual = _target.GetHomepageTemplateListByCompanyId(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedData.Count, actual.Count);
            Assert.AreEqual(expectedData.ElementAt(0).SharingType, actual.ElementAt(0).SharingType);
            Assert.AreEqual(expectedData.ElementAt(0).TemplateName, actual.ElementAt(0).TemplateName);
            Assert.AreEqual(expectedData.ElementAt(1).SharingType, actual.ElementAt(1).SharingType);
            Assert.AreEqual(expectedData.ElementAt(1).SharingType, actual.ElementAt(1).SharingType);
        }

        /// <summary>
        /// Scenario: User clicks on edit button for personal homepage template
        /// Expectation: Status should be success and template details will display with sharing data
        /// </summary>
        [TestMethod]
        public void LoadSharedHomepageTemplateTest()
        {
            //Arrange 
            var expectedData = HomepageTemplateResponse;
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDto);
            _mockHomepageTemplateRepository.Setup(x => x.IsValidTemplate(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateIndividualUserList(It.IsAny<int>())).Returns(AppUserDtoList);
            _mockHomepageTemplateRepository.Setup(x => x.GetAssignedShareHomepageTemplateDepartmentList(It.IsAny<int>())).Returns(DepartmentList);
            const int homepageTemplateId = 2;
            const int companyId = 2;

            //Act
            var actual = _target.LoadSharedHomepageTemplate(homepageTemplateId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedData.Status, actual.Status);
            Assert.AreEqual(expectedData.SharingType, actual.SharingType);
            Assert.AreEqual(expectedData.TemplateName, actual.TemplateName);
            Assert.AreEqual(expectedData.SharingList.Count, actual.SharingList.Count);
            Assert.AreEqual(expectedData.SharingList.ElementAt(0).ItemType, actual.SharingList.ElementAt(0).ItemType);
            Assert.AreEqual(expectedData.SharingList.ElementAt(0).UserName, actual.SharingList.ElementAt(0).UserName);
            Assert.AreEqual(expectedData.SharingList.ElementAt(2).ItemType, actual.SharingList.ElementAt(2).ItemType);
            Assert.AreEqual(expectedData.SharingList.ElementAt(2).Department, actual.SharingList.ElementAt(2).Department);
        }

        /// <summary>
        /// Scenario: User clicks on edit button for personal homepage template
        /// Expectation: Response msg should be no access and template details should not display
        /// </summary>
        [TestMethod]
        public void LoadSharedHomepageTemplateWithNoAccessMessageTest()
        {
            //Arrange 
            var expectedData = new HomepageTemplateResponse { Status = ResponseStatus.NoAccess };
            _mockHomepageTemplateRepository.Setup(x => x.IsValidTemplate(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            const int homepageTemplateId = 2;
            const int companyId = 2;

            //Act
            var actual = _target.LoadSharedHomepageTemplate(homepageTemplateId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedData.Status, actual.Status);
        }

        /// <summary>
        /// Scenario: When user clicks on add button in personal home page admin. User enters details with different sharing options
        /// Expectation: Response status should be success and return newly added homepagetemplate id. Templates should be saved and lightbox should be closed. Added template should display in overview page.
        /// </summary>
        [TestMethod]
        public void SaveHomepageTemplateTest()
        {
            //Arrange 
            const int homepageTemplateId = 2;
            var requestData = HomepageTemplateRequest;
            _mockHomepageTemplateRepository.Setup(x => x.CheckHomepageTemplateExist(It.IsAny<int>(), It.IsAny<string>(), null)).Returns(false);
            _mockHomepageTemplateRepository.Setup(x => x.AddHomepageTemplate(It.IsAny<Data.Entity.HomepageTemplate>())).Returns(homepageTemplateId);
            _mockHomepageTemplateRepository.Setup(x => x.AddIndividualUserToHomepageTemplate(It.IsAny<List<Data.Entity.ShareHomepageTemplateIndividual>>()));
            _mockHomepageTemplateRepository.Setup(x => x.AddDepartmentToHomepageTemplate(It.IsAny<List<Data.Entity.ShareHomepageTemplateDepartment>>()));
            var expectedResult = SaveHomepageTemplateResponse;

            //Act
            var actual = _target.SaveHomepageTemplate(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult.Status, actual.Status);
            Assert.AreEqual(expectedResult.HomepageTemplateId, actual.HomepageTemplateId);
        }

        /// <summary>
        /// Scenario: When user clicks on edit link in personal home page admin. User change details with different sharing data
        /// Expectation: Response status should be success and return newly added homepagetemplate id. Templates should be saved and lightbox should be closed. Changed template should display in overview page with updated details.
        /// </summary>
        [TestMethod]
        public void SaveHomepageTemplateWithEditDataTest()
        {
            //Arrange 
            var requestData = HomepageTemplateRequest;
            requestData.HomepageTemplateId = 2;
            var templateData = new Data.Entity.HomepageTemplate { IsShowThreeColumnsOnPhp = true };
            _mockHomepageTemplateRepository.Setup(x => x.CheckHomepageTemplateExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockHomepageTemplateRepository.Setup(x => x.EditHomepageTemplate(It.IsAny<Data.Entity.HomepageTemplate>()));
            _mockHomepageTemplateRepository.Setup(x => x.GetAssignedShareHomepageTemplateIndividualList(It.IsAny<int>())).Returns(AllreadyAddedUserIdList);
            _mockHomepageTemplateRepository.Setup(x => x.AddIndividualUserToHomepageTemplate(It.IsAny<List<Data.Entity.ShareHomepageTemplateIndividual>>()));
            _mockHomepageTemplateRepository.Setup(x => x.RemoveIndividualSharingForHomepageTemplate(It.IsAny<List<Data.Entity.ShareHomepageTemplateIndividual>>()));
            _mockHomepageTemplateRepository.Setup(x => x.GetAssignedShareHomepageTemplateDepartmentList(It.IsAny<int>())).Returns(AllreadyAddedDepartmentList);
            _mockHomepageTemplateRepository.Setup(x => x.AddDepartmentToHomepageTemplate(It.IsAny<List<Data.Entity.ShareHomepageTemplateDepartment>>()));
            _mockHomepageTemplateRepository.Setup(x => x.RemoveDepartmentSharingForHomepageTemplate(It.IsAny<List<Data.Entity.ShareHomepageTemplateDepartment>>()));
            _mockAppUserRepository.Setup(x => x.AlreadyAddedAppUserListByCompanyId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(AlreadyAddedAppUserList);
            _mockAppUserRepository.Setup(x => x.AlreadyAddedDepartmentListByCompanyId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(AlreadyAddedDepartmentList);
            _mockHomepageTemplateRepository.Setup(x => x.GetTemplatePreference(It.IsAny<int>())).Returns(templateData);
            var expectedResult = SaveHomepageTemplateResponse;

            //Act
            var actual = _target.SaveHomepageTemplate(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult.Status, actual.Status);
            Assert.AreEqual(expectedResult.HomepageTemplateId, actual.HomepageTemplateId);
        }

        /// <summary>
        /// Scenario: When user clicks on edit link in personal home page admin. User change details and delete already assigned sharing list
        /// Expectation: Response status should be success and return newly added homepagetemplate id. Templates should be saved and lightbox should be closed. Changed template should display in overview page with updated details.
        /// </summary>
        [TestMethod]
        public void SaveHomepageTemplateWithDeleteAlreadyAssignSharingListTest()
        {
            //Arrange 
            var requestData = EditHomepageTemplateRequest;
            var templateData = new Data.Entity.HomepageTemplate { IsShowThreeColumnsOnPhp = true };
            _mockHomepageTemplateRepository.Setup(x => x.CheckHomepageTemplateExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockHomepageTemplateRepository.Setup(x => x.EditHomepageTemplate(It.IsAny<Data.Entity.HomepageTemplate>()));
            _mockHomepageTemplateRepository.Setup(x => x.GetAssignedShareHomepageTemplateIndividualList(It.IsAny<int>())).Returns(AllreadyAddedUserIdList);
            _mockHomepageTemplateRepository.Setup(x => x.RemoveIndividualSharingForHomepageTemplate(It.IsAny<List<Data.Entity.ShareHomepageTemplateIndividual>>()));
            _mockHomepageTemplateRepository.Setup(x => x.GetAssignedShareHomepageTemplateDepartmentList(It.IsAny<int>())).Returns(AllreadyAddedDepartmentList);
            _mockHomepageTemplateRepository.Setup(x => x.RemoveDepartmentSharingForHomepageTemplate(It.IsAny<List<Data.Entity.ShareHomepageTemplateDepartment>>()));
            _mockHomepageTemplateRepository.Setup(x => x.GetTemplatePreference(It.IsAny<int>())).Returns(templateData);
            var expectedResult = SaveHomepageTemplateResponse;

            //Act
            var actual = _target.SaveHomepageTemplate(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult.Status, actual.Status);
            Assert.AreEqual(expectedResult.HomepageTemplateId, actual.HomepageTemplateId);
        }

        /// <summary>
        /// Scenario: When user clicks on edit link in personal home page admin. User change sharing type to company
        /// Expectation: Response status should be success and return newly added homepagetemplate id. Templates should be saved and lightbox should be closed. Changed template should display in overview page with updated details.
        /// </summary>
        [TestMethod]
        public void SaveHomepageTemplateWithCompanySharingTest()
        {
            //Arrange 
            var requestData = HomepageTemplateRequestWithCompanySharing;
            var templateData = new Data.Entity.HomepageTemplate {IsShowThreeColumnsOnPhp = true};
            _mockHomepageTemplateRepository.Setup(x => x.CheckHomepageTemplateExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockHomepageTemplateRepository.Setup(x => x.EditHomepageTemplate(It.IsAny<Data.Entity.HomepageTemplate>()));
            _mockHomepageTemplateRepository.Setup(x => x.RemoveShareHomepageTemplateDepartment(It.IsAny<int>()));
            _mockHomepageTemplateRepository.Setup(x => x.RemoveShareHomepageTemplateIndividual(It.IsAny<int>()));
            _mockHomepageTemplateRepository.Setup(x => x.GetTemplatePreference(It.IsAny<int>())).Returns(templateData);
            var expectedResult = SaveHomepageTemplateResponse;

            //Act
            var actual = _target.SaveHomepageTemplate(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult.Status, actual.Status);
            Assert.AreEqual(expectedResult.HomepageTemplateId, actual.HomepageTemplateId);
        }

        /// <summary>
        /// Scenario: When user clicks on edit link in personal home page admin. User changes template name which is allready exist
        /// Expectation: Response status should be personal homepage template already exist. Template allready exist message should display
        /// </summary>
        [TestMethod]
        public void SaveHomepageTemplateWithTemplateAlreadyExistMessageTest()
        {
            //Arrange 
            var requestData = HomepageTemplateRequestWithCompanySharing;
            _mockHomepageTemplateRepository.Setup(x => x.CheckHomepageTemplateExist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            var expectedResult = SaveHomepageTemplateResponseWithTemplateAlreadyExist;

            //Act
            var actual = _target.SaveHomepageTemplate(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult.Status, actual.Status);
        }

        /// <summary>
        /// Scenario: User clicks on delete icon in personal home page admin.
        /// Expectation: Template should be removed from page.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.IsValidTemplate(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockHomepageTemplateRepository.Setup(x => x.DeleteHomepageTemplate(It.IsAny<int>()));
            var deleteHomepageTemplateRequest = new DeleteHomepageTemplateRequest { CompanyId = 1, HomepageTemplateId = 2 };
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actual = _target.DeleteHomepageTemplate(deleteHomepageTemplateRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User changes current companyId and clicks on delete icon in personal home page admin.
        /// Expectation: Status should be no access and template should be removed from page.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateWithNoAccessMessageTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.IsValidTemplate(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockHomepageTemplateRepository.Setup(x => x.DeleteHomepageTemplate(It.IsAny<int>()));
            var deleteHomepageTemplateRequest = new DeleteHomepageTemplateRequest { CompanyId = 1, HomepageTemplateId = 2 };
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.DeleteHomepageTemplate(deleteHomepageTemplateRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test DeleteHomepageTemplate with null request.
        /// Expectation: Result should be no-access response.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.DeleteHomepageTemplate(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: User presses down arrow key from homepage template light box
        /// Expectation: Method should return user and department data. 
        ///</summary>
        [TestMethod]
        public void GetUserAndDepartmentAutoCompleteListForTemplateTest()
        {
            //Arrange 
            var searchText = string.Empty;
            const int userId = 1;
            const int companyId = 2;
            var expectedResult = TestData.UserAndDepartmentAutoCompleteDataSet;
            _mockAppUserRepository.Setup(x => x.GetUserAndDepartmentAutoCompleteListForTemplate(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(TestData.UserAndDepartmentAutoCompleteDataSet);

            //Act
            var actual = _target.GetUserAndDepartmentAutoCompleteListForTemplate(searchText, userId, companyId);

            //Assert
            Assert.AreEqual(actual.Count, expectedResult.Tables[0].Rows.Count);
            Assert.AreEqual(actual.ElementAt(0).ItemType, expectedResult.Tables[0].Rows[0]["Type"].ToString());
            Assert.AreEqual(actual.ElementAt(0).Value, expectedResult.Tables[0].Rows[0]["Value"].ToString());
            Assert.AreEqual(actual.ElementAt(3).ItemType, expectedResult.Tables[0].Rows[3]["Type"].ToString());
            Assert.AreEqual(actual.ElementAt(3).Value, expectedResult.Tables[0].Rows[3]["Value"].ToString());
        }

        /// <summary>
        /// Scenario: User enter geen search text from homepage template light box.
        /// Expectation: Method should return geen properties. 
        ///</summary>
        [TestMethod]
        public void GetUserAndDepartmentAutoCompleteListWithGeenSearchTextTest()
        {
            //Arrange 
            var searchText = DepartmentType.SearchText;
            const int userId = 1;
            const int companyId = 2;
            var expectedResult = TestData.SharingAutoCompleteDataListWithGeenSearchText;

            //Act
            var actual = _target.GetUserAndDepartmentAutoCompleteListForTemplate(searchText, userId, companyId);

            //Assert
            Assert.AreEqual(actual.ElementAt(0).Value, expectedResult[0].Value);
            Assert.AreEqual(actual.ElementAt(0).ItemType, expectedResult[0].ItemType);
            Assert.AreEqual(actual.ElementAt(0).Text, expectedResult[0].Text);
        }

        /// <summary>
        /// Scenario: When user clicks on edit link in personal home page admin. User change details with different sharing data
        /// Expectation: Response status should be already exist and should return already added user and department name.
        /// </summary>
        [TestMethod]
        public void SaveHomepageTemplateWithGroupSharingAndAlreadyExistMessageTest()
        {
            //Arrange 
            var requestData = HomepageTemplateRequest;
            requestData.HomepageTemplateId = 2;
            _mockAppUserRepository.Setup(x => x.AlreadyAddedAppUserListByCompanyId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(UserDetailDataSet);
            _mockAppUserRepository.Setup(x => x.AlreadyAddedDepartmentListByCompanyId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(CompanyDetailDataSet);
            var expectedResult = HomepageTemplateResponseWithAlreadyExistMsg;

            //Act
            var actual = _target.SaveHomepageTemplate(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult.Status, actual.Status);
            Assert.AreEqual(expectedResult.AlreadyAddedUserAndDepartmentList.Count, actual.AlreadyAddedUserAndDepartmentList.Count);
            Assert.AreEqual(expectedResult.AlreadyAddedUserAndDepartmentList[0], actual.AlreadyAddedUserAndDepartmentList[0]);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void SaveHomepageTemplateForNullRequestTest()
        {
            //Act
            var actual = _target.SaveHomepageTemplate(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion
    }
}
