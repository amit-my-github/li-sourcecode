using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Custom filter manager test class
    /// </summary>
    [TestClass]
    public class CustomFilterManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterManager _target;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock homepage template awareness repository
        /// </summary>
        private Mock<IHomepageTemplateAwarenessRepository> _mockHomepageTemplateAwarenessRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock preselection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock share preselection profiles repository
        /// </summary>
        private Mock<ISharePreSelectionProfilesRepository> _mockSharePreSelectionProfilesRepository;

        /// <summary>
        /// The mock share preselection profile department repository
        /// </summary>
        private Mock<ISharePreSelectionProfileDepartmentRepository> _mockSharePreSelectionProfileDepartmentRepository;

        /// <summary>
        /// The custom filter manager unit of work
        /// </summary>
        private ICustomFilterManagerUnitOfWork _customFilterManagerUnitOfWork;

        /// <summary>
        /// The alert pre selection profile mapping repository
        /// </summary>
        private Mock<IAlertPreSelectionProfileMappingRepository> _mockAlertPreSelectionProfileMappingRepository;

        /// <summary>
        /// The mock share pre selection profile repository
        /// </summary>
        private Mock<ISharePreSelectionProfileRepository> _mockSharePreSelectionProfileRepository;

        /// <summary>
        /// The mock custom filter authorization
        /// </summary>
        private Mock<ICustomFilterAuthorization> _mockCustomFilterAuthorization;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock custom filter notification sender
        /// </summary>
        private Mock<ICustomFilterNotificationSender> _mockCustomFilterNotificationSender;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock awareness widget manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetManager;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock pre selection profile group repository
        /// </summary>
        private Mock<IPreSelectionProfileGroupRepository> _mockPreSelectionProfileGroupRepository;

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
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockHomepageTemplateAwarenessRepository = new Mock<IHomepageTemplateAwarenessRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharePreSelectionProfilesRepository = new Mock<ISharePreSelectionProfilesRepository>();
            _mockSharePreSelectionProfileDepartmentRepository = new Mock<ISharePreSelectionProfileDepartmentRepository>();
            _mockAlertPreSelectionProfileMappingRepository = new Mock<IAlertPreSelectionProfileMappingRepository>();
            _mockSharePreSelectionProfileRepository = new Mock<ISharePreSelectionProfileRepository>();
            _mockCustomFilterNotificationSender = new Mock<ICustomFilterNotificationSender>();
            _mockCustomFilterAuthorization = new Mock<ICustomFilterAuthorization>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPreSelectionProfileGroupRepository = new Mock<IPreSelectionProfileGroupRepository>();
            _customFilterManagerUnitOfWork = new CustomFilterManagerUnitOfWork(_mockHomepageAwarenessRepository.Object, _mockHomepageTemplateAwarenessRepository.Object, _mockCompanySiteAccessRepository.Object, _mockPreSelectionProfilesRepository.Object, _mockAlertRepository.Object, _mockSharePreSelectionProfilesRepository.Object, _mockSharePreSelectionProfileDepartmentRepository.Object, _mockAlertPreSelectionProfileMappingRepository.Object, _mockSharePreSelectionProfileRepository.Object, _mockCompanyRepository.Object, _mockAppUserRepository.Object, _mockPreSelectionProfileGroupRepository.Object, _mockUserPreferencesRepository.Object);
            _target = new CustomFilterManager(SubSiteCode.LegalIntelligence, _customFilterManagerUnitOfWork, _mockCustomFilterAuthorization.Object, _mockAppUserRepository.Object, _mockCustomFilterNotificationSender.Object, _mockUserPreferencesRepository.Object, _mockAwarenessWidgetManager.Object)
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

        #region Methods

        /// <summary>
        /// Scenario: Test method for delete custom filter related data.
        /// Expectation: Delete function should call repository methods to update custom filter data.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMappingData(It.IsAny<int>())).Returns(AlertProfileMappingData);
            _mockAlertRepository.Setup(x => x.UpdateAlertData(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>())).Verifiable();
            _mockAlertRepository.Setup(x => x.DeleteAlertPreSelectionProfileMapping(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfilesRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.UpdateByCustomFilterId(It.IsAny<int>())).Verifiable();

            //Act
            _target.Delete(1);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
            _mockHomepageTemplateAwarenessRepository.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockAlertRepository.Verify();
            _mockSharePreSelectionProfilesRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockPreSelectionProfilesRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for delete custom filter related data without alert profile mapping data.
        /// Expectation: Delete function should call repository methods to update custom filter data without alert profile mapping data.
        /// </summary>
        [TestMethod]
        public void DeleteWithNonAlertProfileMappingDataTest()
        {
            //Arrange
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMappingData(It.IsAny<int>())).Returns(EmptyAlertProfileMappingData);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.UpdateByCustomFilterId(It.IsAny<int>())).Verifiable();

            //Act
            _target.Delete(1);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
            _mockHomepageTemplateAwarenessRepository.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockSharePreSelectionProfilesRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockPreSelectionProfilesRepository.Verify();
            _mockAlertRepository.Verify(x => x.UpdateAlertData(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>()), Times.Never);
            _mockAlertRepository.Verify(x => x.DeleteAlertPreSelectionProfileMapping(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is verifying custom filter deletion when alert edit search profile request is on.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void DeleteCustomFilterEditSearchProfileOnTest()
        {
            //Arrange
            var requestData = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "Tested-Remarks",
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                Day = string.Empty,
                SearchType = SearchType.Basic,
                UserId = 1,
                IsSeparateCc = false,
                SearchInformation = new SearchInformation { SearchText = "*", SortBy = TextSearchSortOrder.RelevanceDesc },
                IsEditSearchProfile = true
            };
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.DeleteAlertCustomFilterMapping(It.IsAny<int>())).Verifiable();
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.GetCustomFilterIds(It.IsAny<int>())).Returns(new List<int>() { 1 });

            //Act
            _target.SaveAlertCustomFilterMapping(requestData, null, 1);

            //Assert
            _mockAlertPreSelectionProfileMappingRepository.Verify(x => x.DeleteAlertCustomFilterMapping(It.IsAny<int>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method is verifying custom filter saving.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterTest()
        {
            //Arrange
            var requestData = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "Tested-Remarks",
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                Day = string.Empty,
                SearchType = SearchType.Basic,
                UserId = 1,
                IsSeparateCc = false,
                SearchInformation = new SearchInformation { SearchText = "*", SortBy = TextSearchSortOrder.RelevanceDesc },

            };
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.SaveAlertCustomFilterMapping(It.IsAny<int>(), It.IsAny<List<int>>())).Verifiable();

            //Act
            _target.SaveAlertCustomFilterMapping(requestData, new List<int>() { 1 }, 1);

            //Assert
            _mockAlertPreSelectionProfileMappingRepository.Verify(x => x.SaveAlertCustomFilterMapping(It.IsAny<int>(), It.IsAny<List<int>>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method is verifying saving of custom filter when edit
        /// search profile reqeust is on.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterEditSearchProfileOnTest()
        {
            //Arrange
            var requestData = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "Tested-Remarks",
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                Day = string.Empty,
                SearchType = SearchType.Basic,
                UserId = 1,
                IsSeparateCc = false,
                SearchInformation = new SearchInformation { SearchText = "*", SortBy = TextSearchSortOrder.RelevanceDesc },
                IsEditSearchProfile = true
            };
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.SaveAlertCustomFilterMapping(It.IsAny<int>(), It.IsAny<List<int>>())).Verifiable();
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.GetCustomFilterIds(It.IsAny<int>())).Returns((ICollection<int>)null);

            //Act
            _target.SaveAlertCustomFilterMapping(requestData, new List<int>() { 1 }, 1);

            //Assert
            _mockAlertPreSelectionProfileMappingRepository.Verify(x => x.SaveAlertCustomFilterMapping(It.IsAny<int>(), It.IsAny<List<int>>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method is verifying saving of custom filter when edit
        /// search profile reqeust is on.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void EditCustomFilterEditSearchProfileOnTest()
        {
            //Arrange
            var requestData = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "Tested-Remarks",
                IsEmail = true,
                Frequency = AlertFrequency.Daily,
                Day = string.Empty,
                SearchType = SearchType.Basic,
                UserId = 1,
                IsSeparateCc = false,
                SearchInformation = new SearchInformation { SearchText = "*", SortBy = TextSearchSortOrder.RelevanceDesc },
                IsEditSearchProfile = true
            };
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.SaveAlertCustomFilterMapping(It.IsAny<int>(), It.IsAny<List<int>>())).Verifiable();
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.GetCustomFilterIds(It.IsAny<int>())).Returns(new List<int>() { 2, 3, 9 });

            //Act
            _target.SaveAlertCustomFilterMapping(requestData, new List<int>() { 1, 9 }, 1);

            //Assert
            _mockAlertPreSelectionProfileMappingRepository.Verify(x => x.SaveAlertCustomFilterMapping(It.IsAny<int>(), It.IsAny<List<int>>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method is for delete custom filter.
        /// Expectation: Response should be success.
        /// </summary>
        [TestMethod]
        public void DeleteCustomFilterMethodTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileList(It.IsAny<ICollection<int>>())).Returns(PreSelectionProfileData);
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetSharingInformation(It.IsAny<int>())).Returns(SharingInformation);
            _mockAppUserRepository.Setup(x => x.GetUserEmails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(UserEmail);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMappingData(It.IsAny<int>())).Returns(AlertProfileMappingData);
            _mockAlertRepository.Setup(x => x.UpdateAlertData(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>())).Verifiable();
            _mockAlertRepository.Setup(x => x.DeleteAlertPreSelectionProfileMapping(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.DeleteCustomFilter(It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfilesRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.UpdateByCustomFilterId(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.DeleteCustomFilter(DeleteCustomFilterRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockAlertRepository.Verify(x => x.UpdateAlertData(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>()), Times.AtLeastOnce);
            _mockAlertRepository.Verify(x => x.DeleteAlertPreSelectionProfileMapping(It.IsAny<int>(), It.IsAny<int>()), Times.AtLeastOnce);
            _mockHomepageAwarenessRepository.Verify(x => x.DeleteByCustomFilterId(It.IsAny<int>()), Times.Once);
            _mockHomepageTemplateAwarenessRepository.Verify(x => x.DeleteCustomFilter(It.IsAny<int>()), Times.Once);
            _mockSharePreSelectionProfilesRepository.Verify(x => x.DeleteByCustomFilterId(It.IsAny<int>()), Times.Once);
            _mockSharePreSelectionProfileDepartmentRepository.Verify(x => x.DeleteByCustomFilterId(It.IsAny<int>()), Times.Once);
            _mockPreSelectionProfilesRepository.Verify(x => x.UpdateByCustomFilterId(It.IsAny<int>()), Times.Once);

        }

        /// <summary>
        /// Scenario: Test method is for delete custom filter for custom filter which is shared .
        /// Expectation: Response should be success.
        /// </summary>
        [TestMethod]
        public void SharedUserDeleteCustomFilterMethodTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileList(It.IsAny<ICollection<int>>())).Returns(PreSelectionProfileData);
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetSharingInformation(It.IsAny<int>())).Returns(SharingInformation);
            _mockAppUserRepository.Setup(x => x.GetUserEmails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(UserEmail);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMappingData(It.IsAny<int>())).Returns(AlertProfileMappingData);
            _mockAlertRepository.Setup(x => x.UpdateAlertData(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>())).Verifiable();
            _mockAlertRepository.Setup(x => x.DeleteAlertPreSelectionProfileMapping(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfileRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharePreSelectionProfileDepartmentData(It.IsAny<int>(), It.IsAny<int>())).Returns(SharingDetails);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.AddExcludeSharingData(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.DeleteCustomFilter(DeleteCustomFilterRequestForSharedUser);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockAlertRepository.Verify(x => x.UpdateAlertData(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>()), Times.AtLeastOnce);
            _mockAlertRepository.Verify(x => x.DeleteAlertPreSelectionProfileMapping(It.IsAny<int>(), It.IsAny<int>()), Times.AtLeastOnce);
            _mockHomepageAwarenessRepository.Verify(x => x.DeleteByCustomFilterId(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockSharePreSelectionProfileRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockSharePreSelectionProfilesRepository.Verify(x => x.AddExcludeSharingData(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is for delete custom filter for custom filter which is shared with group.
        /// Expectation: Response should be success.
        /// </summary>
        [TestMethod]
        public void SharedUserDeleteCustomFilterWithSharingGroupTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileList(It.IsAny<ICollection<int>>())).Returns(PreSelectionProfileData);
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetSharingInformation(It.IsAny<int>())).Returns(SharingGroupInformation);
            _mockAppUserRepository.Setup(x => x.GetUserEmails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(UserEmail);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(CustomFilterData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMappingData(It.IsAny<int>())).Returns(AlertProfileMappingData);
            _mockAlertRepository.Setup(x => x.UpdateAlertData(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>())).Verifiable();
            _mockAlertRepository.Setup(x => x.DeleteAlertPreSelectionProfileMapping(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByCustomFilterId(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfileRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharePreSelectionProfileDepartmentData(It.IsAny<int>(), It.IsAny<int>())).Returns(SharingDetails);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.AddExcludeSharingData(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.DeleteCustomFilter(DeleteCustomFilterRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockAlertRepository.Verify(x => x.UpdateAlertData(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>()), Times.AtLeastOnce);
            _mockAlertRepository.Verify(x => x.DeleteAlertPreSelectionProfileMapping(It.IsAny<int>(), It.IsAny<int>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method is for delete custom filter with no access to custom filter.
        /// Expectation: Response should be no access.
        /// </summary>
        [TestMethod]
        public void DeleteCustomFilterWithNoAccessTest()
        {
            //Arrange
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeMultipleCustomFilters(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(false);

            //Act
            var actual = _target.DeleteCustomFilter(DeleteCustomFilterRequestForSharedUser);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method for testing the Get the custom filter profile data method.
        /// Expectation: Response should be success
        /// </summary>
        [TestMethod]
        public void GetCustomFilterProfileDataTest()
        {
            //Arrange
            const int customFilterId = 21;
            const int userId = 20;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilterDetail);

            //Act
            var actual = _target.GetCustomFilterProfileData(customFilterId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(2, actual.TextFilterData.Count);
            Assert.AreEqual(CustomFilterDetail.ProfileData, actual.ProfileDataFromNewSearch);
        }

        /// <summary>
        /// Scenario: Test method for testing the Get the custom filter profile data method.
        /// Expectation: Response should be success
        /// </summary>
        [TestMethod]
        public void GetCustomFilterProfileDataWhenNoCustomFilterTest()
        {
            //Arrange
            const int customFilterId = 21;
            const int userId = 20;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns((PreSelectionProfileDTO)null);

            //Act
            var actual = _target.GetCustomFilterProfileData(customFilterId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual.Status);
            Assert.AreEqual(0, actual.TextFilterData.Count);
            Assert.AreEqual(null, actual.ProfileDataFromNewSearch);
        }

        /// <summary>
        /// Scenario: Test method for testing the Get the custom filter profile data method when No access is there.
        /// Expectation: Response should be no access
        /// </summary>
        [TestMethod]
        public void GetCustomFilterProfileDataWhenNoAccessTest()
        {
            //Arrange
            const int customFilterId = 21;
            const int userId = 20;
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterById(It.IsAny<int>())).Returns(CustomFilterDetail);

            //Act
            var actual = _target.GetCustomFilterProfileData(customFilterId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for testing Update the custom filter profile data method.
        /// Expectation: Response should not be success.
        /// </summary>
        [TestMethod]
        public void UpdateCustomFilterProfileDataTest()
        {
            //Arrange
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.UpdateCustomFilterProfileData(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwarenessOnHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.UpdateCustomFilterProfileData(CustomFilter);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(1, CustomFilter.TextFilterData.Count);
            Assert.AreEqual("[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]}]", CustomFilter.ProfileData);
            _mockPreSelectionProfilesRepository.Verify(x => x.UpdateCustomFilterProfileData(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Method for testing Update the custom filter profile data method when no access is there.
        /// Expectation: Response should be No access
        /// </summary>
        [TestMethod]
        public void UpdateCustomFilterProfileDataWhenNoAccessTest()
        {
            //Arrange
            _mockCustomFilterAuthorization.Setup(x => x.AuthorizeCustomFilter(It.IsAny<PreSelectionProfileDTO>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.UpdateCustomFilterProfileData(CustomFilter);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the custom filter data.
        /// </summary>
        /// <value>
        /// The custom filter data.
        /// </value>
        private static PreSelectionProfileDTO CustomFilterData
        {
            get
            {
                return new PreSelectionProfileDTO
                {
                    CompanyId = 526,
                    ProfileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]",
                    TextFilterData = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}"
                };
            }
        }

        /// <summary>
        /// Gets the alert profile mapping data.
        /// </summary>
        /// <value>
        /// The alert profile mapping data.
        /// </value>
        private static DataSet AlertProfileMappingData
        {
            get
            {
                var dataset = new DataSet("DataSet") { Locale = CultureInfo.InvariantCulture };
                using (var dataTable = new DataTable("DataTeble"))
                {
                    dataTable.Locale = CultureInfo.InvariantCulture;
                    dataTable.Columns.Add("Id", typeof(int));
                    dataTable.Columns.Add("CompId", typeof(int));
                    dataTable.Columns.Add("PastPreselectionProfileData", typeof(string));
                    dataTable.Columns.Add("IsExternalPreSelectionProfileUsed", typeof(bool));
                    var row = dataTable.NewRow();
                    row["Id"] = 1;
                    row["CompId"] = 1;
                    row["PastPreselectionProfileData"] = null;
                    row["IsExternalPreSelectionProfileUsed"] = false;
                    dataTable.Rows.Add(row);
                    row = dataTable.NewRow();
                    row["Id"] = 1;
                    row["CompId"] = 526;
                    row["PastPreselectionProfileData"] = "<PastProfiles><PreselectionProfileData><MetaFilterData><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]]]></MetaFilterData><TextFilterData><![CDATA[{\"1\":{\"SearchText\":\"wet\",\"NotText\":\"\",\"ThesaurusOption\":\"MET_THESAURUS\",\"IsExtendedSearch\":false}}]]></TextFilterData></PreselectionProfileData></PastProfiles>";
                    row["IsExternalPreSelectionProfileUsed"] = true;
                    dataTable.Rows.Add(row);
                    row = dataTable.NewRow();
                    row["Id"] = 1;
                    row["CompId"] = 526;
                    row["PastPreselectionProfileData"] = "<PastProfiles><PreselectionProfileData><MetaFilterData><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]]]></MetaFilterData><TextFilterData><![CDATA[{\"1\":{\"SearchText\":\"wet\",\"NotText\":\"\",\"ThesaurusOption\":\"MET_THESAURUS\",\"IsExtendedSearch\":false}}]]></TextFilterData></PreselectionProfileData></PastProfiles>";
                    row["IsExternalPreSelectionProfileUsed"] = false;
                    dataTable.Rows.Add(row);
                    dataset.Tables.Add(dataTable);
                }
                return dataset;
            }
        }

        /// <summary>
        /// Gets the empty alert profile mapping data.
        /// </summary>
        /// <value>
        /// The empty alert profile mapping data.
        /// </value>
        private static DataSet EmptyAlertProfileMappingData
        {
            get
            {
                var dataset = new DataSet { Locale = CultureInfo.InvariantCulture };
                using (var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture })
                {
                    dataTable.Columns.Add("Id");
                    dataTable.Columns.Add("CompId");
                    dataTable.Columns.Add("PastPreselectionProfileData");
                    dataTable.Columns.Add("IsExternalPreSelectionProfileUsed");
                    dataset.Tables.Add(dataTable);
                }
                return dataset;
            }
        }

        /// <summary>
        /// Gets the delete custom filter request.
        /// </summary>
        /// <value>
        /// The delete custom filter request.
        /// </value>
        private static DeleteCustomFilterRequest DeleteCustomFilterRequest
        {
            get
            {
                return new DeleteCustomFilterRequest
                {
                    CompanyId = 526,
                    CustomFilterIds = new List<int> { 1 },
                    UserId = 1,
                    IsSendNotificationEmailToSharedUsers = true
                };
            }
        }

        /// <summary>
        /// Gets the delete custom filter request for shared user.
        /// </summary>
        /// <value>
        /// The delete custom filter request for shared user.
        /// </value>
        private static DeleteCustomFilterRequest DeleteCustomFilterRequestForSharedUser
        {
            get
            {
                return new DeleteCustomFilterRequest
                {
                    CompanyId = 526,
                    CustomFilterIds = new List<int> { 1 },
                    UserId = 2,
                    IsSendNotificationEmailToSharedUsers = true
                };
            }
        }

        /// <summary>
        /// Gets the pre selection profile data.
        /// </summary>
        /// <value>
        /// The pre selection profile data.
        /// </value>
        private static List<PreSelectionProfileDTO> PreSelectionProfileData
        {
            get
            {
                return new List<PreSelectionProfileDTO>
                {
                    new PreSelectionProfileDTO
                    {
                        ID = 1100,
                        Name = "Delete custom filter test",
                        Remarks = "",
                        UserID = 1,
                        MarkDeleted = false,
                        ProfileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]",
                        TextFilterData = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}",
                        SharingType = SharingTypes.Private,
                        UserFullName = "UserAbc"
                    }
                };
            }
        }

        /// <summary>
        /// Gets the sharing information.
        /// </summary>
        /// <value>
        /// The sharing information.
        /// </value>
        private static PreSelectionProfileDTO SharingInformation
        {
            get
            {
                return new PreSelectionProfileDTO
                {
                    UserID = 1,
                    SharingType = SharingTypes.Private
                };
            }
        }

        /// <summary>
        /// Gets the sharing group information.
        /// </summary>
        /// <value>
        /// The sharing group information.
        /// </value>
        private static PreSelectionProfileDTO SharingGroupInformation
        {
            get
            {
                return new PreSelectionProfileDTO
                {
                    UserID = 1,
                    SharingType = SharingTypes.Group
                };
            }
        }

        /// <summary>
        /// Gets the user email.
        /// </summary>
        /// <value>
        /// The user email.
        /// </value>
        private static DataSet UserEmail
        {
            get
            {
                var dataSet = new DataSet("UserEmail") { Locale = CultureInfo.InvariantCulture };
                using (var dataTable = new DataTable("UserEmailTable"))
                {
                    dataTable.Locale = CultureInfo.InvariantCulture;
                    dataTable.Columns.Add("Email");
                    var row = dataTable.NewRow();
                    row["Email"] = "User.User.comx";
                    dataTable.Rows.Add(row);
                    dataSet.Tables.Add(dataTable);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the sharing details.
        /// </summary>
        /// <value>
        /// The sharing details.
        /// </value>
        private static DataSet SharingDetails
        {
            get
            {
                var dataSet = new DataSet("SharingDetails") { Locale = CultureInfo.InvariantCulture };
                using (var dataTable = new DataTable("SharingDetailTable"))
                {
                    dataTable.Locale = CultureInfo.InvariantCulture;
                    dataTable.Columns.Add("CT", typeof(int));
                    var dataTable2 = new DataTable { Locale = CultureInfo.InvariantCulture };
                    dataTable2.Columns.Add("SharingType", typeof(int));
                    var row = dataTable.NewRow();
                    row["CT"] = 1;
                    dataTable.Rows.Add(row);
                    var row2 = dataTable2.NewRow();
                    row2["SharingType"] = SharingTypes.Company;
                    dataTable2.Rows.Add(row2);
                    dataSet.Tables.Add(dataTable);
                    dataSet.Tables.Add(dataTable2);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the custom filter detail.
        /// </summary>
        /// <value>
        /// The custom filter detail.
        /// </value>
        private static PreSelectionProfileDTO CustomFilterDetail
        {
            get
            {
                return new PreSelectionProfileDTO
                {
                    CompanyId = 526,
                    ProfileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]",
                    TextFilterData = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}",
                    Name = "Custom filter"
                };
            }
        }

        /// <summary>
        /// Gets the custom filter.
        /// </summary>
        /// <value>
        /// The custom filter.
        /// </value>
        private static CustomFilterRequest CustomFilter
        {
            get
            {
                var requestData = new CustomFilterRequest
                {
                    Id = 1,
                    UserId = 21,
                    ProfileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]}]"
                };
                requestData.TextFilterData.AddRange(TextFilter);

                return requestData;
            }
        }

        /// <summary>
        /// Gets the text filter.
        /// </summary>
        /// <value>
        /// The text filter.
        /// </value>
        private static List<TextFilter> TextFilter
        {
            get
            {
                return new List<TextFilter>
                {
                    new TextFilter
                    {
                        IsExtendedSearch = true,
                        NotText = "Test",
                        SearchText = "Test",
                        ThesaurusOption = "Test"
                    }
                };
            }
        }

        #endregion
    }
}
