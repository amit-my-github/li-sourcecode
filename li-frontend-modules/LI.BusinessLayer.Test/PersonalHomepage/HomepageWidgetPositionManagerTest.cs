using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HomepageWidgetPosition = LI.Data.Entity.HomepageWidgetPosition;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Homepage widget position manager class
    /// </summary>
    [TestClass]
    public class HomepageWidgetPositionManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageWidgetPositionManager _target;

        /// <summary>
        /// The homepage user preference repository
        /// </summary>
        private Mock<IHomepageWidgetPositionRepository> _mockHomepageWidgetPositionRepository;

        /// <summary>
        /// The homepage user preference repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockHomepageWidgetPositionRepository = new Mock<IHomepageWidgetPositionRepository>();
            _mockHomepageWidgetPositionRepository.SetupAllProperties();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserPreferencesRepository.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _target = new HomepageWidgetPositionManager(SubSiteCode.LegalIntelligence, _mockHomepageWidgetPositionRepository.Object, _mockUserPreferencesRepository.Object, _mockCompanyRepository.Object, _mockAppUserRepository.Object)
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
        /// Scenario: When user enable Knowhow widget from user preference setting
        /// Expectation: When user enable knowhow widget from user setting page set widget position after already added and also insert in database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddKnowhowWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            userPreference.IsShowInternalKnowhowWidgetOnPhp = false;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: When user enable custom filter widget from user preference setting
        /// Expectation: When user enable custom filter widget from user setting page set widget position after already added and also insert in database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddCustomFilterWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            userPreference.IsShowCustomFilterWidgetOnPhp = false;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user enable rss widget from user preference setting
        /// Expectation: When user enable rss widget from user setting page set widget position after already added and also insert in database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddRssWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            userPreference.IsShowRssFeedWidgetOnPhp = false;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user enable last search widget from user preference setting
        /// Expectation: When user enable last search widget from user setting page set widget position after already added and also insert in database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddLastSearchWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            userPreference.IsShowLastSearchWidgetOnPhp = false;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user enable alert widget from user preference setting
        /// Expectation: When user enable alert widget from user setting page set widget position after already added and also insert in database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddAlertWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            userPreference.IsShowAlertWidgetOnPhp = false;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user enable source widget from user preference setting
        /// Expectation: When user enable source widget from user setting page set widget position after already added and also insert in database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddSourceWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            userPreference.IsShowSourceWidgetOnPhp = false;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: When user enable dossier widget from user preference setting
        /// Expectation: When user enable dossier widget from user setting page set widget position after already added and also insert in database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddDossierWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            userPreference.IsShowDossierWidgetOnPhp = false;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user enable custom filter widget from user preference setting
        /// Expectation: When user enable custom filter widget from user setting page set widget position after already added and also insert in database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddCatalogWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            userPreference.IsShowLibraryCatalogWidgetOnPhp = false;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user disable two widget from user preference setting
        /// Expectation: When user disable two widget from user setting page delete widget position from database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionRemoveTwoWidgetTest()
        {
            //Arrange
            var data = AllHomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            var userPreferenceRequest = UserPreferenceRequestRemoveTwo;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.DeleteWidgetPositionByUserIdAndWidgetId(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user disable all widgets from user preference setting
        /// Expectation: When user disable all widget from user setting page delete widget position from database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionRemoveAllWidgetTest()
        {
            //Arrange
            var data = AllHomepageWidgetPositionDTOList;
            var userPreference = UserPreference;
            var userPreferenceRequest = UserPreferenceRequestRemoveAll;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.DeleteWidgetPositionByUserIdAndWidgetId(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user enable all widget from user preference setting
        /// Expectation: When user enable all widget from user setting page delete widget position from database table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddAllWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreferenceForAddAll;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify();
        }

        /// <summary>
        /// Scenario: When new user logged in and user clicked on save button only without configuring the positions and no prior widget positions set
        /// Expectation: Add all the enabled widgets in HomepageWidgetPosition table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionAddAllEnabledWidgetWhenNewUserTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            var userPreference = UserPreferenceForAddAll;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify();
        }

        /// <summary>
        /// Scenario: When old user logged in and change the user preference settings and no widget positioning is done prior to this event.
        /// Expectation: Add all the enabled widgets in HomepageWidgetPosition table.
        ///</summary>
        [TestMethod]
        public void AdjustWidgetPositionForOldUserTest()
        {
            //Arrange
            var data = new List<HomepageWidgetPositionDTO>();
            var userPreference = UserPreferenceForAddAll;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify();
        }

        /// <summary>
        /// Scenario: When old user logged in and change the user preference settings, no widget positioning is done prior to this event and company enabled to show seperate internal widget.
        /// Expectation: Add all the enabled widgets in HomepageWidgetPosition table.
        ///</summary>
        [TestMethod]
        public void AddCompanyInternalWidgetForNewUsersTest()
        {
            //Arrange
            var data = new List<HomepageWidgetPositionDTO>();
            var userPreference = UserPreferenceForAddAll;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockCompanyRepository.Setup(x => x.IsShowSeparateWidgetForCompanyInternalNews(It.IsAny<int>())).Returns(true);

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Exactly(11));

        }

        /// <summary>
        /// Scenario: When company admin turn off flag for seperate widget and user save the preference.
        /// Expectation: Delete the company internal new widget from the positioning.
        ///</summary>
        [TestMethod]
        public void DeleteCompanyInternalWidgetTest()
        {
            //Arrange
            var data = HomepageWidgetPositionDTOList;
            data.Add(new HomepageWidgetPositionDTO() { UserId = 113724, RowNumber = 3, ColumnNumber = 3, Widget = HomepageWidget.CompanyInternalNews });
            var userPreference = UserPreferenceForAddAll;
            var userPreferenceRequest = UserPreferenceRequest;
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockHomepageWidgetPositionRepository.Setup(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.IsWidgetExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(data);
            _mockCompanyRepository.Setup(x => x.IsShowSeparateWidgetForCompanyInternalNews(It.IsAny<int>())).Returns(false);
            _mockHomepageWidgetPositionRepository.Setup(x => x.DeleteWidgetPositionByUserIdAndWidgetId(It.IsAny<int>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.AdjustWidgetPosition(userPreference, userPreferenceRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.AddHomepageWidgetPosition(It.IsAny<HomepageWidgetPosition>()), Times.Exactly(9));
            _mockHomepageWidgetPositionRepository.Verify(x => x.DeleteWidgetPositionByUserIdAndWidgetId(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user load the personal homepage and widgets should be align according to user preference but passes zero as userId
        /// Expectation: Result should be empty list.
        ///</summary>
        [TestMethod]
        public void GetHomepageWidgetsPositionByUserIdNullTest()
        {
            //Act
            var actual = _target.GetHomepageWidgetsPositionByUserId(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When user load the personal homepage and widgets should be align according to user preference
        /// Expectation: Result should be not be null and returns the default layout according to two columns layout
        ///</summary>
        [TestMethod]
        public void GetHomepageWidgetsPositionByUserIdTwoColumnDefaultLayoutTest()
        {
            //Arrange
            const int userId = 1;
            const int companyId = 1;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns((ICollection<HomepageWidgetPositionDTO>)null);
            _mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserPreferenceTwoColumnLayout);

            //Act
            var actual = _target.GetHomepageWidgetsPositionByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.Count);
            Assert.AreEqual(HomepageWidget.LatestSearches, actual.ElementAt(0).WidgetName);
            Assert.AreEqual(1, actual.ElementAt(0).RowNumber);
            Assert.AreEqual(1, actual.ElementAt(0).ColumnNumber);
            Assert.AreEqual(HomepageWidget.Sources, actual.ElementAt(1).WidgetName);
            Assert.AreEqual(1, actual.ElementAt(1).RowNumber);
            Assert.AreEqual(2, actual.ElementAt(1).ColumnNumber);
            Assert.AreEqual(HomepageWidget.News, actual.ElementAt(2).WidgetName);
            Assert.AreEqual(2, actual.ElementAt(2).RowNumber);
            Assert.AreEqual(1, actual.ElementAt(2).ColumnNumber);
            Assert.AreEqual(HomepageWidget.Dossiers, actual.ElementAt(3).WidgetName);
            Assert.AreEqual(2, actual.ElementAt(3).RowNumber);
            Assert.AreEqual(2, actual.ElementAt(3).ColumnNumber);
            Assert.AreEqual(HomepageWidget.Knowhow, actual.ElementAt(4).WidgetName);
            Assert.AreEqual(3, actual.ElementAt(4).RowNumber);
            Assert.AreEqual(1, actual.ElementAt(4).ColumnNumber);
        }

        /// <summary>
        /// Scenario: When user load the personal homepage and widgets should be align according to user preference
        /// Expectation: Result should be not be null and returns the default layout according to three columns layout
        ///</summary>
        [TestMethod]
        public void GetHomepageWidgetsPositionByUserIdThreeColumnDefaultLayoutTest()
        {
            //Arrange
            const int userId = 1;
            const int companyId = 1;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns((ICollection<HomepageWidgetPositionDTO>)null);
            _mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserPreferenceThreeColumnLayout);

            //Act
            var actual = _target.GetHomepageWidgetsPositionByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Count);
            Assert.AreEqual(HomepageWidget.LatestSearches, actual.ElementAt(0).WidgetName);
            Assert.AreEqual(1, actual.ElementAt(0).RowNumber);
            Assert.AreEqual(1, actual.ElementAt(0).ColumnNumber);
            Assert.AreEqual(HomepageWidget.Sources, actual.ElementAt(1).WidgetName);
            Assert.AreEqual(1, actual.ElementAt(1).RowNumber);
            Assert.AreEqual(2, actual.ElementAt(1).ColumnNumber);
            Assert.AreEqual(HomepageWidget.News, actual.ElementAt(2).WidgetName);
            Assert.AreEqual(1, actual.ElementAt(2).RowNumber);
            Assert.AreEqual(3, actual.ElementAt(2).ColumnNumber);
            Assert.AreEqual(HomepageWidget.Dossiers, actual.ElementAt(3).WidgetName);
            Assert.AreEqual(2, actual.ElementAt(3).RowNumber);
            Assert.AreEqual(1, actual.ElementAt(3).ColumnNumber);
            Assert.AreEqual(HomepageWidget.Alerts, actual.ElementAt(4).WidgetName);
            Assert.AreEqual(2, actual.ElementAt(4).RowNumber);
            Assert.AreEqual(2, actual.ElementAt(4).ColumnNumber);
        }

        /// <summary>
        /// Scenario: When user load the personal homepage and widgets should be align according to user preference
        /// Expectation: Result should be not be null and returns the default layout as user saved by using configure lightbox
        ///</summary>
        [TestMethod]
        public void GetHomepageWidgetsPositionByUserIdTest()
        {
            //Arrange
            const int userId = 1;
            var widgetsPositions = HomepageWidgetPositionDTOList;
            const int companyId = 1;
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockCompanyRepository.Setup(x => x.DisplayKnowhowOnPhp(It.IsAny<int>())).Returns(true);
            _mockHomepageWidgetPositionRepository.Setup(x => x.GetHomepageWidgetsPositionByUserId(It.IsAny<int>())).Returns(widgetsPositions);
            _mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserPreferenceThreeColumnLayout);

            //Act
            var actual = _target.GetHomepageWidgetsPositionByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(widgetsPositions.ElementAt(0).Widget, actual.ElementAt(0).WidgetName);
            Assert.AreEqual(widgetsPositions.ElementAt(0).RowNumber, actual.ElementAt(0).RowNumber);
            Assert.AreEqual(widgetsPositions.ElementAt(0).ColumnNumber, actual.ElementAt(0).ColumnNumber);
            Assert.AreEqual(widgetsPositions.ElementAt(1).Widget, actual.ElementAt(1).WidgetName);
            Assert.AreEqual(widgetsPositions.ElementAt(1).RowNumber, actual.ElementAt(1).RowNumber);
            Assert.AreEqual(widgetsPositions.ElementAt(1).ColumnNumber, actual.ElementAt(1).ColumnNumber);
            Assert.AreEqual(widgetsPositions.ElementAt(2).Widget, actual.ElementAt(2).WidgetName);
            Assert.AreEqual(widgetsPositions.ElementAt(2).RowNumber, actual.ElementAt(2).RowNumber);
            Assert.AreEqual(widgetsPositions.ElementAt(2).ColumnNumber, actual.ElementAt(2).ColumnNumber);
            Assert.AreEqual(widgetsPositions.ElementAt(3).Widget, actual.ElementAt(3).WidgetName);
            Assert.AreEqual(widgetsPositions.ElementAt(3).RowNumber, actual.ElementAt(3).RowNumber);
            Assert.AreEqual(widgetsPositions.ElementAt(3).ColumnNumber, actual.ElementAt(3).ColumnNumber);
        }

        /// <summary>
        /// Scenario: When user load the configure lightbox than column layout should be according to user selected 
        /// Expectation: Result should be not be null and returns 2
        ///</summary>
        [TestMethod]
        public void GetHomepageLayoutByUserIdTwoColumnTest()
        {
            //Arrange
            const int userId = 1;
            _mockUserPreferencesRepository.Setup(x => x.IsThreeColumnLayoutOnPhpByUserId(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetHomepageLayoutByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual);
        }

        /// <summary>
        /// Scenario: When user load the configure lightbox than column layout should be according to user selected 
        /// Expectation: Result should be not be null and returns 3
        ///</summary>
        [TestMethod]
        public void GetHomepageLayoutByUserIdThreeColumnTest()
        {
            //Arrange
            const int userId = 1;
            _mockUserPreferencesRepository.Setup(x => x.IsThreeColumnLayoutOnPhpByUserId(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetHomepageLayoutByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual);
        }

        /// <summary>
        /// Scenario: When user load the configure lightbox than column layout should be according to user selected but user id is passed zero
        /// Expectation: Result should be not be null and returns 0
        ///</summary>

        [TestMethod]
        public void GetHomepageLayoutByUserIdZeroColumnTest()
        {
            //Act
            var actual = _target.GetHomepageLayoutByUserId(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
        }

        /// <summary>
        /// Scenario: When user want to save the positions of widget according to the user preference but passes null as argument
        /// Expectation: DeleteAllWidgetPositionByUserId and SaveWidgetsPosition should not be called
        ///</summary>
        [TestMethod]
        public void SaveWidgetsPositionNullTest()
        {
            //Act
            _target.SaveWidgetsPosition(null);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.DeleteAllWidgetPositionByUserId(It.IsAny<int>()), Times.Never);
            _mockHomepageWidgetPositionRepository.Verify(x => x.SaveWidgetsPosition(It.IsAny<int>(), It.IsAny<ICollection<HomepageWidgetPosition>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user want to save the positions of widget according to the user preference
        /// Expectation: DeleteAllWidgetPositionByUserId and SaveWidgetsPosition should be called once
        ///</summary>
        [TestMethod]
        public void SaveWidgetsPositionTest()
        {
            //Arrange
            var homepageWidgetsPosition = new List<Model.BusinessModel.PersonalHomepage.HomepageWidgetPosition>
            {
                new Model.BusinessModel.PersonalHomepage.HomepageWidgetPosition {WidgetName = HomepageWidget.LatestSearches, RowNumber = 1, ColumnNumber = 1},
                new Model.BusinessModel.PersonalHomepage.HomepageWidgetPosition {WidgetName = HomepageWidget.Sources, RowNumber = 1, ColumnNumber = 2},
                new Model.BusinessModel.PersonalHomepage.HomepageWidgetPosition {WidgetName = HomepageWidget.News, RowNumber = 1, ColumnNumber = 3},
                new Model.BusinessModel.PersonalHomepage.HomepageWidgetPosition {WidgetName = HomepageWidget.Alerts, RowNumber = 2, ColumnNumber = 1},
                new Model.BusinessModel.PersonalHomepage.HomepageWidgetPosition {WidgetName = HomepageWidget.Dossiers, RowNumber = 2, ColumnNumber = 2}
            };
            var configureWidgetsPositionRequest = new ConfigureWidgetsPositionRequest
            {
                UserId = 114754
            };
            configureWidgetsPositionRequest.HomepageWidgetsPosition.AddRange(homepageWidgetsPosition);

            //Act
            _target.SaveWidgetsPosition(configureWidgetsPositionRequest);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.DeleteAllWidgetPositionByUserId(It.IsAny<int>()), Times.Once);
            _mockHomepageWidgetPositionRepository.Verify(x => x.SaveWidgetsPosition(It.IsAny<int>(), It.IsAny<ICollection<HomepageWidgetPosition>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user want to save the positions of widget according to the user preference and the previous data related to widgets position will get deleted but passes zero as user id
        /// Expectation: DeleteAllWidgetPositionByUserId should not be called
        ///</summary>
        [TestMethod]
        public void DeleteAllWidgetPositionByUserIdWithZeroAsUserIdTest()
        {
            //Act
            _target.DeleteAllWidgetPositionByUserId(0);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.DeleteAllWidgetPositionByUserId(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user want to save the positions of widget according to the user preference and the previous data related to widgets position will get deleted
        /// Expectation: DeleteAllWidgetPositionByUserId should be called once
        ///</summary>
        [TestMethod]
        public void DeleteAllWidgetPositionByUserIdTest()
        {
            //Arrange
            const int userId = 114754;

            //Act
            _target.DeleteAllWidgetPositionByUserId(userId);

            //Assert
            _mockHomepageWidgetPositionRepository.Verify(x => x.DeleteAllWidgetPositionByUserId(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user has set off all the widget from user setting page and add click on save button.
        /// Expectation: By default news widget will be add.
        ///</summary>
        [TestMethod]
        public void AddWidgetPositionWhenNoWidgetIsSetToOnTest()
        {
            //Act
            var po = new PrivateType(typeof(HomepageWidgetPositionManager));
            var actual = po.InvokeStatic("AddWidgetForPositioning", new object[] { HomepageWidget.News, new Dictionary<string, bool>() }, CultureInfo.InvariantCulture) as Dictionary<string, bool>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(HomepageWidget.News, actual.ElementAt(0).Key);
            Assert.AreEqual(true, actual.ElementAt(0).Value);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the user preference for add all.
        /// </summary>
        /// <value>
        /// The user preference for add all.
        /// </value>
        private static UserPreference UserPreferenceForAddAll
        {
            get
            {
                return new UserPreference
                {
                    UserID = 113724,
                    IsShowAlertWidgetOnPhp = false,
                    IsShowDossierWidgetOnPhp = false,
                    IsShowSourceWidgetOnPhp = false,
                    IsShowRssFeedWidgetOnPhp = false,
                    IsShowLastSearchWidgetOnPhp = false,
                    IsShowInternalKnowhowWidgetOnPhp = false,
                    IsShowCustomFilterWidgetOnPhp = false,
                    IsShowThreeColumnsOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = false
                };
            }
        }

        /// <summary>
        /// Gets the user preference for remove two.
        /// </summary>
        /// <value>
        /// The user preference for remove two.
        /// </value>
        private static UserPreference UserPreference
        {
            get
            {
                return new UserPreference
                {
                    UserID = 113724,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowThreeColumnsOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = true,
                    IsShowLibraryCatalogWidgetOnPhp = true
                };
            }
        }

        /// <summary>
        /// Gets the user preference request remove two.
        /// </summary>
        /// <value>
        /// The user preference request remove two.
        /// </value>
        private static UserPreferenceRequest UserPreferenceRequestRemoveTwo
        {
            get
            {
                return new UserPreferenceRequest
                {
                    UserId = 113724,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = false,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowInternalKnowhowWidgetOnPhp = false,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowThreeColumnsOnPhp = true
                };
            }
        }

        /// <summary>
        /// Gets the user preference request.
        /// </summary>
        /// <value>
        /// The user preference request.
        /// </value>
        private static UserPreferenceRequest UserPreferenceRequest
        {
            get
            {
                return new UserPreferenceRequest
                {
                    UserId = 113724,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowThreeColumnsOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = true,
                    IsShowLibraryCatalogWidgetOnPhp = true
                };
            }
        }

        /// <summary>
        /// Gets the user preference request.
        /// </summary>
        /// <value>
        /// The user preference request.
        /// </value>
        private static UserPreferenceRequest UserPreferenceRequestRemoveAll
        {
            get
            {
                return new UserPreferenceRequest
                {
                    UserId = 113724,
                    IsShowAlertWidgetOnPhp = false,
                    IsShowDossierWidgetOnPhp = false,
                    IsShowSourceWidgetOnPhp = false,
                    IsShowRssFeedWidgetOnPhp = false,
                    IsShowLastSearchWidgetOnPhp = false,
                    IsShowInternalKnowhowWidgetOnPhp = false,
                    IsShowCustomFilterWidgetOnPhp = false,
                    IsShowThreeColumnsOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = false
                };
            }
        }

        /// <summary>
        /// Gets the homepage widget position DTO list.
        /// </summary>
        /// <value>
        /// The homepage widget position DTO list.
        /// </value>
        private static ICollection<HomepageWidgetPositionDTO> HomepageWidgetPositionDTOList
        {
            get
            {
                return new List<HomepageWidgetPositionDTO>()
                {
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 1, ColumnNumber = 1, Widget =  HomepageWidget.Dossiers},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 1, ColumnNumber = 2, Widget =  HomepageWidget.Sources},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 1, ColumnNumber = 3, Widget =  HomepageWidget.News},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 2, ColumnNumber = 1, Widget =  HomepageWidget.LatestSearches},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 2, ColumnNumber = 2, Widget =  HomepageWidget.LibraryCatalog}
                };
            }
        }

        /// <summary>
        /// Gets all homepage widget position DTO list.
        /// </summary>
        /// <value>
        /// All homepage widget position DTO list.
        /// </value>
        private static ICollection<HomepageWidgetPositionDTO> AllHomepageWidgetPositionDTOList
        {
            get
            {
                return new List<HomepageWidgetPositionDTO>()
                {
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 1, ColumnNumber = 2, Widget =  HomepageWidget.Sources},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 1, ColumnNumber = 3, Widget =  HomepageWidget.News},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 2, ColumnNumber = 1, Widget =  HomepageWidget.LatestSearches},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 2, ColumnNumber = 2, Widget =  HomepageWidget.CustomFilters},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 2, ColumnNumber = 3, Widget =  HomepageWidget.Knowhow},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 3, ColumnNumber = 1, Widget =  HomepageWidget.Alerts},
                    new HomepageWidgetPositionDTO() {  UserId = 113724, RowNumber = 3, ColumnNumber = 2, Widget =  HomepageWidget.Rss}
                };
            }
        }

        /// <summary>
        /// Gets the user preference two column layout.
        /// </summary>
        /// <value>
        /// The user preference two column layout.
        /// </value>
        private static UserPreference UserPreferenceTwoColumnLayout
        {
            get
            {
                return new UserPreference
                {
                    UserID = 113724,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowThreeColumnsOnPhp = false,
                    IsShowCustomLinkWidgetOnPhp = true
                };
            }
        }

        /// <summary>
        /// Gets the user preference three column layout.
        /// </summary>
        /// <value>
        /// The user preference three column layout.
        /// </value>
        private static UserPreference UserPreferenceThreeColumnLayout
        {
            get
            {
                return new UserPreference
                {
                    UserID = 113724,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowInternalKnowhowWidgetOnPhp = false,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowThreeColumnsOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = true
                };
            }
        }

        #endregion
    }
}