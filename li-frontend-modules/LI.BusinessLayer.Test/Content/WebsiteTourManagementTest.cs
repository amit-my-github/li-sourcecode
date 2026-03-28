using LI.BusinessLayer.Content;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using LI.Model.BusinessModel.Content;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using WebsiteTour = LI.Data.Entity.WebsiteTour;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Website tour management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class WebsiteTourManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IWebsiteTourManagement _target;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock website tour repository
        /// </summary>
        private Mock<IWebsiteTourRepository> _mockWebsiteTourRepository;

        /// <summary>
        /// The mock website tour visit repository
        /// </summary>
        private Mock<IWebsiteTourVisitRepository> _mockWebsiteTourVisitRepository;

        /// <summary>
        /// The mock unit of work
        /// </summary>
        private Mock<IWebsiteTourUnitOfWork> _mockWebsiteTourUnitOfWork;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockWebsiteTourRepository = new Mock<IWebsiteTourRepository>();
            _mockWebsiteTourVisitRepository = new Mock<IWebsiteTourVisitRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockWebsiteTourUnitOfWork = new Mock<IWebsiteTourUnitOfWork>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new WebsiteTourManagement(SubSiteCode.LegalIntelligence, _mockWebsiteTourRepository.Object, _mockWebsiteTourVisitRepository.Object, _mockSubSiteInformation.Object, _mockWebsiteTourUnitOfWork.Object, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test get tours.
        /// Expectation: Returns tours in response. 
        /// </summary>
        [TestMethod]
        public void GetToursTest()
        {
            //Arrange
            _mockWebsiteTourRepository.Setup(x => x.GetTours()).Returns(Tours);

            //Act
            var actual = _target.GetTours();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get tours by category.
        /// Expectation: Returns tours in response. 
        /// </summary>
        [TestMethod]
        public void GetToursByCategoryTest()
        {
            //Arrange
            const int userId = 1;
            const string code = "SEARCH";
            _mockWebsiteTourRepository.Setup(x => x.GetToursByCategory(It.IsAny<int>(), It.IsAny<string>())).Returns(SearchTours);

            //Act
            var actual = _target.GetToursByCategory(userId, code);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for StartWebsiteTour
        /// Expectation: Repository call should be performed to mark as started.
        /// </summary>
        [TestMethod]
        public void StartWebsiteTourTest()
        {
            //Arrange
            WebsiteTourVisit param = null;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1 });
            _mockWebsiteTourVisitRepository.Setup(x => x.MarkStarted(It.IsAny<WebsiteTourVisit>())).Callback((WebsiteTourVisit websiteTourVisit) => param = websiteTourVisit);
            var request = new WebsiteTourVisitRequest { WebsiteTourCode = WebsiteTourCode.MainPage, UserId = 10 };

            //Act
            _target.StartWebsiteTour(request);

            //Assert
            Assert.IsNotNull(param);
            Assert.AreEqual(1, param.WebsiteTourId);
            Assert.AreEqual(10, param.UserId);
        }

        /// <summary>
        /// Scenario: Test method for StartWebsiteTour with null
        /// Expectation: Repository call should not be performed to mark as started.
        /// </summary>
        [TestMethod]
        public void StartWebsiteTourWithNullTest()
        {
            //Arrange
            WebsiteTourVisit param = null;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1 });
            _mockWebsiteTourVisitRepository.Setup(x => x.MarkStarted(It.IsAny<WebsiteTourVisit>())).Callback((WebsiteTourVisit websiteTourVisit) => param = websiteTourVisit);

            //Act
            _target.StartWebsiteTour(null);

            //Assert
            Assert.IsNull(param);
        }

        /// <summary>
        /// Scenario: Test method for StartWebsiteTour for inactive tour
        /// Expectation: Repository call should not be performed to mark as started.
        /// </summary>
        [TestMethod]
        public void StartWebsiteTourForInactiveTourTest()
        {
            //Arrange
            WebsiteTourVisit param = null;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns((WebsiteTour)null);
            _mockWebsiteTourVisitRepository.Setup(x => x.MarkStarted(It.IsAny<WebsiteTourVisit>())).Callback((WebsiteTourVisit websiteTourVisit) => param = websiteTourVisit);
            var request = new WebsiteTourVisitRequest { WebsiteTourCode = WebsiteTourCode.MainPage, UserId = 10, RemindMe = true };

            //Act
            _target.StartWebsiteTour(request);

            //Assert
            Assert.IsNull(param);
        }

        /// <summary>
        /// Scenario: Test method for CompleteWebsiteTour
        /// Expectation: Repository call should be performed to mark as completed.
        /// </summary>
        [TestMethod]
        public void CompleteWebsiteTourTest()
        {
            //Arrange
            WebsiteTourVisit param = null;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1 });
            _mockWebsiteTourVisitRepository.Setup(x => x.MarkCompleted(It.IsAny<WebsiteTourVisit>())).Callback((WebsiteTourVisit websiteTourVisit) => param = websiteTourVisit);
            var request = new WebsiteTourVisitRequest { WebsiteTourCode = WebsiteTourCode.MainPage, UserId = 10 };

            //Act
            _target.CompleteWebsiteTour(request);

            //Assert
            Assert.IsNotNull(param);
            Assert.AreEqual(1, param.WebsiteTourId);
            Assert.AreEqual(10, param.UserId);
        }

        /// <summary>
        /// Scenario: Test method for CompleteWebsiteTour with null
        /// Expectation: Repository call should not be performed to mark as completed.
        /// </summary>
        [TestMethod]
        public void CompleteWebsiteTourWithNullTest()
        {
            //Arrange
            WebsiteTourVisit param = null;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1 });
            _mockWebsiteTourVisitRepository.Setup(x => x.MarkCompleted(It.IsAny<WebsiteTourVisit>())).Callback((WebsiteTourVisit websiteTourVisit) => param = websiteTourVisit);

            //Act
            _target.CompleteWebsiteTour(null);

            //Assert
            Assert.IsNull(param);
        }

        /// <summary>
        /// Scenario: Test method for CompleteWebsiteTour for inactive tour
        /// Expectation: Repository call should not be performed to mark as completed.
        /// </summary>
        [TestMethod]
        public void CompleteWebsiteTourForInactiveTourTest()
        {
            //Arrange
            WebsiteTourVisit param = null;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns((WebsiteTour)null);
            _mockWebsiteTourVisitRepository.Setup(x => x.MarkCompleted(It.IsAny<WebsiteTourVisit>())).Callback((WebsiteTourVisit websiteTourVisit) => param = websiteTourVisit);
            var request = new WebsiteTourVisitRequest { WebsiteTourCode = WebsiteTourCode.MainPage, UserId = 10 };

            //Act
            _target.CompleteWebsiteTour(request);

            //Assert
            Assert.IsNull(param);
        }

        /// <summary>
        /// Scenario: Test method for SetTourReminder
        /// Expectation: Repository call should be performed.
        /// </summary>
        [TestMethod]
        public void SetTourReminderTest()
        {
            //Arrange
            WebsiteTourVisit param = null;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1 });
            _mockWebsiteTourVisitRepository.Setup(x => x.SetTourReminder(It.IsAny<WebsiteTourVisit>())).Callback((WebsiteTourVisit websiteTourVisit) => param = websiteTourVisit);
            var request = new WebsiteTourVisitRequest { WebsiteTourCode = WebsiteTourCode.MainPage, UserId = 10, RemindMe = true };

            //Act
            _target.SetTourReminder(request);

            //Assert
            Assert.IsNotNull(param);
            Assert.AreEqual(1, param.WebsiteTourId);
            Assert.AreEqual(10, param.UserId);
            Assert.AreEqual(true, param.RemindMe);
            Assert.AreEqual(DateTime.Today.AddDays(1), param.RemindMeOn);
        }

        /// <summary>
        /// Scenario: Test method for SetTourReminder with null
        /// Expectation: Repository call should not be performed.
        /// </summary>
        [TestMethod]
        public void SetTourReminderWithNullTest()
        {
            //Arrange
            WebsiteTourVisit param = null;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1 });
            _mockWebsiteTourVisitRepository.Setup(x => x.SetTourReminder(It.IsAny<WebsiteTourVisit>())).Callback((WebsiteTourVisit websiteTourVisit) => param = websiteTourVisit);

            //Act
            _target.SetTourReminder(null);

            //Assert
            Assert.IsNull(param);
        }

        /// <summary>
        /// Scenario: Test method for SetTourReminder for inactive tour
        /// Expectation: Repository call should not be performed to mark as completed.
        /// </summary>
        [TestMethod]
        public void SetTourReminderForInactiveTourTest()
        {
            //Arrange
            WebsiteTourVisit param = null;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns((WebsiteTour)null);
            _mockWebsiteTourVisitRepository.Setup(x => x.SetTourReminder(It.IsAny<WebsiteTourVisit>())).Callback((WebsiteTourVisit websiteTourVisit) => param = websiteTourVisit);
            var request = new WebsiteTourVisitRequest { WebsiteTourCode = WebsiteTourCode.MainPage, UserId = 10 };

            //Act
            _target.SetTourReminder(request);

            //Assert
            Assert.IsNull(param);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.MainPage });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 6, 5, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.MainPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for old user
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOldUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.MainPage });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 7, 6, 5, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.MainPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour with reminder
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourWithReminderTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.MainPage });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 6, 6, 5, 30, 45, DateTimeKind.Unspecified), RemindMe = true, RemindMeOn = new DateTime(2018, 8, 28, 0, 0, 0, DateTimeKind.Unspecified) });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.MainPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }


        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour with reminder having tomorrow date 
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourWithTomorrowReminderDateTests()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.MainPage });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 6, 6, 5, 30, 45, DateTimeKind.Unspecified), RemindMe = true, RemindMeOn = new DateTime(2018, 8, 29, 3, 23, 45, DateTimeKind.Unspecified) });
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.MainPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour with start date
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourWithStartDateTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.MainPage });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 7, 5, 30, 45, DateTimeKind.Unspecified), StartDate = new DateTime(2018, 8, 7, 10, 30, 45, DateTimeKind.Unspecified), HasRecord = true });

            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.MainPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour with inactive tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourWithInactiveTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns((WebsiteTour)null);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.MainPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourNewUserWhenAutoTriggerSetTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.TourOverview, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 9, 5, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.TourOverview, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfDossiersForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Dossiers, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 222, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.DossierRepository.GetCountOfDossiersByUserId(It.IsAny<int>())).Returns(0);
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Dossiers, new DateTime(2018, 8, 8, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for old user when AutoTrigger set for tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfDossiersForOldUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Dossiers, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 222, CreateDate = new DateTime(2016, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.DossierRepository.GetCountOfDossiersByUserId(It.IsAny<int>())).Returns(0);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Dossiers, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for old user with IsNewFeature
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOldUserWithIsNewFeatureTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.TourOverview, IsNewFeature = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 7, 6, 5, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.TourOverview, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method get website tour response.
        /// Expectation: Result should not null and website tour response.
        /// </summary>
        [TestMethod]
        public void GetWebsiteToursTest()
        {
            //Arrange
            const int expectedTotalResultCount = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetWebsiteTours(It.IsAny<int>(), It.IsAny<int>())).Returns(WebsiteTours);
            _mockWebsiteTourRepository.Setup(x => x.GetWebsiteToursCount()).Returns(1);

            //Act
            var actual = _target.GetWebsiteTours(1);

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.WebsiteTours.First();
            Assert.AreEqual(1, response.Id);
            Assert.AreEqual("MAIN_PAGE", response.Code);
            Assert.AreEqual("GENERAL", response.Category);
            Assert.AreEqual(false, response.IsNewFeature);
            Assert.AreEqual(false, response.AutoTrigger);
            Assert.AreEqual(true, response.IsEnabled);
            Assert.AreEqual(expectedTotalResultCount, actual.TotalResult, "Total Result are equal");
        }

        /// <summary>
        /// Scenario: Test method for update website tour response.
        /// Expectation: Result should be success on website tour response.
        /// </summary>
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockWebsiteTourRepository.Setup(x => x.Update(It.IsAny<WebsiteTour>())).Returns(true);

            //Act
            var actual = _target.Update(WebsiteTour);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfAdvancedSearchForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AdvancedSearch, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AdvancedSearch, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for search tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfSearchForOldUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Search, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 222, CreateDate = new DateTime(2016, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Search, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));
            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for source tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfSourcesForOldUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Sources, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 222, CreateDate = new DateTime(2016, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Sources, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for search tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfSearchForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Search, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 2, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Sources, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfSourcesForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Sources, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 2, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Sources, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for academic bookshop tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfAcademicBookshopForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshop, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 2, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AcademicBookshop, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for academic bookshop tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfAcademicBookshopForOldUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshop, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 222, CreateDate = new DateTime(2016, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AcademicBookshop, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for academic bookshop tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfAcademicBookshopNewFeatureForOldUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.TourOverview, IsNewFeature = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AcademicBookshop, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user with previous tour status when AutoTrigger set for source tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfSourcesForNewUserPreviousTourStatusTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Sources, AutoTrigger = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 2, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AlertPage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified) }).Returns(new WebsiteTourVisitDTO { HasRecord = true, StartDate = new DateTime(2018, 8, 25, 3, 23, 45, DateTimeKind.Unspecified), EndDate = new DateTime(2018, 8, 25, 3, 25, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 2, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Sources, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user with previous tour status when AutoTrigger set for search tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfSearchForNewUserPreviousTourStatusTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Sources, AutoTrigger = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 2, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.MainPage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified) }).Returns(new WebsiteTourVisitDTO { HasRecord = true, StartDate = new DateTime(2018, 8, 25, 3, 23, 45, DateTimeKind.Unspecified), EndDate = new DateTime(2018, 8, 25, 3, 25, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 2, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Search, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour With previous tour has completed for new user when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsPreviousTourCheckForAutoTriggerForNotCompletedPreviousTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AdvancedSearch, AutoTrigger = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Search, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) }).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true, StartDate = new DateTime(2018, 9, 26, 7, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AdvancedSearch, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour With previous tour has disable tour when autoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsPreviousTourCheckForAutoTriggerForDisablePreviousTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AdvancedSearch, AutoTrigger = true }).Returns((WebsiteTour)null);
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AdvancedSearch, new DateTime(2018, 9, 27, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour With previous tour has completed on same day and when trigger on next day(s). 
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsPreviousTourCheckForAutoTriggerForPreviousCompletedTodayAndTriggerNextDayTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AdvancedSearch, AutoTrigger = true })
            .Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Search, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) })
            .Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true, StartDate = new DateTime(2018, 9, 26, 7, 30, 45, DateTimeKind.Unspecified), EndDate = new DateTime(2018, 9, 26, 7, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AdvancedSearch, new DateTime(2018, 9, 27, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IsAutoTriggerTourOfPersonalHomepageForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 2 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageDossierRepository.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageRssFeedRepository.GetRssFeedsCount(It.IsAny<int>())).Returns(0);
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.PersonalHomepage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of personal homepage for fail by get awareness count more than zero.
        /// Expectation: Result should be false.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PersonalHomepageAutoTriggerTourFailByGetAwarenessCountMoreThanZeroTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 2 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(1);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageDossierRepository.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageRssFeedRepository.GetRssFeedsCount(It.IsAny<int>())).Returns(0);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.PersonalHomepage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of personal homepage for fail by get added dossier count more than zero.
        /// Expectation: Result should be false.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PersonalHomepageAutoTriggerTourFailByGetAddedDossierCountMoreThanZeroTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 2 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageDossierRepository.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(1);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageRssFeedRepository.GetRssFeedsCount(It.IsAny<int>())).Returns(0);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.PersonalHomepage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of Personals the homepage automatic trigger tour fail by get added source count more than zero.
        /// Expectation: Result should be false.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PersonalHomepageAutoTriggerTourFailByGetAddedSourceCountMoreThanZeroTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 2 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageDossierRepository.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageRssFeedRepository.GetRssFeedsCount(It.IsAny<int>())).Returns(0);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.PersonalHomepage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of Personals the homepage automatic trigger tour fail by get pinned custom filter count for user more than zero.
        /// Expectation: Result should be false.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PersonalHomepageAutoTriggerTourFailByGetPinnedCustomFilterCountForUserMoreThanZeroTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 2 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageDossierRepository.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(1);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageRssFeedRepository.GetRssFeedsCount(It.IsAny<int>())).Returns(0);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.PersonalHomepage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of Personals the homepage automatic trigger tour fail by get RSS feeds count more than zero.
        /// Expectation: Result should be false.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PersonalHomepageAutoTriggerTourFailByGetRssFeedsCountMoreThanZeroTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 2 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageDossierRepository.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageRssFeedRepository.GetRssFeedsCount(It.IsAny<int>())).Returns(1);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.PersonalHomepage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of Personals the homepage automatic trigger tour fail by user create one month finish.
        /// Expectation: Result should be false.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PersonalHomepageAutoTriggerTourFailByUserCreateOneMonthFinishTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 6, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 6, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 9, 8, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 10 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageDossierRepository.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageRssFeedRepository.GetRssFeedsCount(It.IsAny<int>())).Returns(0);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.PersonalHomepage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of Personals the homepage automatic trigger tour true when disable main tour.
        /// Expectation: Result should be true.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IsAutoTriggerTourOfPersonalHomepageForCheckDisableMainTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true }).Returns((WebsiteTour)null);
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 8, 8, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 10 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageDossierRepository.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageRssFeedRepository.GetRssFeedsCount(It.IsAny<int>())).Returns(0);
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.PersonalHomepage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of Personals the homepage automatic trigger tour for not completed main page tour.
        /// Expectation: Result should be true.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IsAutoTriggerTourOfPersonalHomepageForNotCompletedMainTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.PersonalHomepage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) })
                .Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), StartDate = new DateTime(2018, 8, 8, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 8, 8, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 10 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetHomepageAwarenessCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageDossierRepository.GetAddedDossierOnHomepageCount(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(It.IsAny<int>())).Returns(0);
            _mockWebsiteTourUnitOfWork.Setup(x => x.HomepageRssFeedRepository.GetRssFeedsCount(It.IsAny<int>())).Returns(0);
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.PersonalHomepage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for tour is enable.
        /// Expectation: Result should be true for active tour.
        /// </summary>
        [TestMethod]
        public void IsActiveTourTest()
        {
            //Arrange
            const bool expected = true;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour() { IsEnabled = true });

            //Act
            var actual = _target.IsActiveTour(WebsiteTourCode.Search);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for tour is disable.
        /// Expectation: Result should be false it.
        /// </summary>
        [TestMethod]
        public void IsActiveTourDisableTest()
        {
            //Arrange
            const bool expected = false;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns<WebsiteTour>(null);

            //Act
            var actual = _target.IsActiveTour(WebsiteTourCode.AlertPage);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfAlertsForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AlertPage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 1, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AlertRepository.GetAlertsCountByUserId(It.IsAny<int>())).Returns(0);
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AlertPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for old user when AutoTrigger set for tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfAlertsForOldUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AlertPage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 264, CreateDate = new DateTime(2016, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AlertRepository.GetAlertsCountByUserId(It.IsAny<int>())).Returns(0);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AlertPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user already created alert when AutoTrigger set for tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfAlertsForUserCreatedAlertTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AlertPage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 2, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AlertRepository.GetAlertsCountByUserId(It.IsAny<int>())).Returns(1);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AlertPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for previous tour check not completed when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfAlertsForUserNotCompletedPreviousTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AlertPage, AutoTrigger = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Dossiers, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) }).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true, StartDate = new DateTime(2018, 9, 26, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 2, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AlertRepository.GetAlertsCountByUserId(It.IsAny<int>())).Returns(0);
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AlertPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of Alerts automatic trigger tour fail by user create one month finish.
        /// Expectation: Result should be false.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IsAutoTriggerTourOfAlertsTourFailByUserCreateOneMonthFinishTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AlertPage, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 6, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 6, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 9, 8, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 10 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AlertRepository.GetAlertsCountByUserId(It.IsAny<int>())).Returns(0);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AlertPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of Alerts automatic trigger tour true when disable Dossiers tour.
        /// Expectation: Result should be true.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void IsAutoTriggerTourOfAlertsForCheckDisableDossiersTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AlertPage, AutoTrigger = true })
                .Returns((WebsiteTour)null);
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 8, 8, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 10 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AlertRepository.GetAlertsCountByUserId(It.IsAny<int>())).Returns(0);
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AlertPage, new DateTime(2018, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method to get website tour count.
        /// Expectation: Returns count of unvisited and newly added tours.
        /// </summary>
        [TestMethod]
        public void GetToursCountTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourUnitOfWork.Setup(x => x.UserPreferencesRepository.GetWebsiteTourPageLastVisitedOn(It.IsAny<int>())).Returns(DateTime.Now);
            _mockWebsiteTourRepository.Setup(x => x.GetUnvisitedToursCount(It.IsAny<int>(), It.IsAny<DateTime?>())).Returns(5);

            //Act
            var actual = _target.GetUnvisitedToursCount(userId);

            //Assert
            Assert.AreEqual(5, actual);
        }

        /// <summary>
        /// Scenario: Test method to get website tour count with zero count.
        /// Expectation: Returns count of unvisited and newly added tours.
        /// </summary>
        [TestMethod]
        public void GetToursCountWithZeroCountTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourUnitOfWork.Setup(x => x.UserPreferencesRepository.GetWebsiteTourPageLastVisitedOn(It.IsAny<int>())).Returns(new DateTime(2018, 07, 31, 00, 00, 00, DateTimeKind.Unspecified));
            _mockWebsiteTourRepository.Setup(x => x.GetUnvisitedToursCount(It.IsAny<int>(), It.IsAny<DateTime?>())).Returns(0);

            //Act
            var actual = _target.GetUnvisitedToursCount(userId);

            //Assert
            Assert.AreEqual(0, actual);
        }

        /// <summary>
        /// Scenario: Test method to update website tour page lastVisited date.
        /// Expectation: Updates website tour page lastVisited date.
        /// </summary>
        [TestMethod]
        public void UpdateWebsiteTourPageLastVisitedOnTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourUnitOfWork.Setup(x => x.UserPreferencesRepository.UpdateWebsiteTourPageLastVisitedOn(It.IsAny<int>())).Verifiable();

            //Act
            _target.UpdateWebsiteTourPageLastVisitedOn(userId);

            //Assert
            _mockWebsiteTourUnitOfWork.Verify(x => x.UserPreferencesRepository);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user but dossier has created in system when AutoTrigger set for tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfDossiersForUserHasDossierTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 8, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Dossiers, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 8, 4, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 222, CreateDate = new DateTime(2018, 8, 9, 7, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            _mockWebsiteTourUnitOfWork.Setup(x => x.DossierRepository.GetCountOfDossiersByUserId(It.IsAny<int>())).Returns(1);

            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Dossiers, new DateTime(2016, 8, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for newsletters tour is enable.
        /// Expectation: Result should be true for active newsletters tour.
        /// </summary>
        [TestMethod]
        public void IsActiveNewslettersTourTest()
        {
            //Arrange
            const bool expected = true;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour() { IsEnabled = true });

            //Act
            var actual = _target.IsActiveTour(WebsiteTourCode.Newsletters);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for newsletters tour is disable.
        /// Expectation: Result should be false it.
        /// </summary>
        [TestMethod]
        public void IsActiveNewslettersTourDisableTest()
        {
            //Arrange
            const bool expected = false;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns<WebsiteTour>(null);

            //Act
            var actual = _target.IsActiveTour(WebsiteTourCode.Newsletters);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfNewslettersForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 9, 15, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Newsletters, AutoTrigger = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 9, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Dossiers, AutoTrigger = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 9, 6, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Dossiers, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 9, 15, 7, 30, 45, DateTimeKind.Unspecified) })
                .Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 9, 4, 7, 30, 45, DateTimeKind.Unspecified), StartDate = new DateTime(2018, 9, 8, 7, 30, 45, DateTimeKind.Unspecified), EndDate = new DateTime(2018, 9, 8, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true }).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 9, 4, 7, 30, 45, DateTimeKind.Unspecified), StartDate = new DateTime(2018, 9, 8, 7, 30, 45, DateTimeKind.Unspecified), EndDate = new DateTime(2018, 9, 8, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 9, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 9, 15, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 4 });
            const bool expected = true;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Newsletters, new DateTime(2018, 9, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of newsletters automatic trigger tour true when disable dossiers tour.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfNewslettersForCheckDisableDossiersTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 9, 15, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Newsletters, AutoTrigger = true }).Returns((WebsiteTour)null);
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 9, 15, 7, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 9, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 9, 15, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 4 });
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Newsletters, new DateTime(2018, 9, 28, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour of newsletters automatic trigger tour true when start date is greater then now.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfNewslettersForCheckStartDateTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 9, 10, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Newsletters, AutoTrigger = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 9, 10, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Newsletters, AutoTrigger = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2018, 9, 10, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.Newsletters, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 9, 15, 7, 30, 45, DateTimeKind.Unspecified) })
               .Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2018, 9, 4, 7, 30, 45, DateTimeKind.Unspecified), StartDate = new DateTime(2018, 9, 8, 7, 30, 45, DateTimeKind.Unspecified), EndDate = new DateTime(2018, 9, 8, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true }).Returns((WebsiteTourVisitDTO)null);
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser { CreateDate = new DateTime(2018, 9, 4, 7, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2018, 9, 15, 7, 30, 45, DateTimeKind.Unspecified), LogOnCount = 4 });
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.Newsletters, new DateTime(2018, 9, 10, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when AutoTrigger set for tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfInfoPanelForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2021, 5, 10, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.InfoPanel });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2021, 6, 1, 5, 30, 45, DateTimeKind.Unspecified) });
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.InfoPanel, new DateTime(2021, 6, 11, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for old user when AutoTrigger set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfInfoPanelForOldUserTest()
        {
            //Arrange
            const int userId = 1;
            var infoPanelClickEventCount = new SolrResult { NumberFound = 0 };
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2021, 5, 10, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.InfoPanel, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2020, 6, 1, 5, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 10, CreateDate = new DateTime(2020, 6, 1, 5, 30, 45, DateTimeKind.Unspecified), LastLogOnBySso = new DateTime(2021, 6, 11, 5, 30, 45, DateTimeKind.Unspecified), UserID = 1, CurrentLogIn = new DateTime(2021, 7, 17, 5, 30, 45, DateTimeKind.Unspecified) });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(infoPanelClickEventCount);

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.InfoPanel, new DateTime(2021, 5, 10, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for old user of info panel for user has clicked on info panel
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfInfoPanelForUserHasClickedIInfoPanelTest()
        {
            //Arrange
            const int userId = 1;
            var infoPanelClickEventCount = new SolrResult { NumberFound = 1 };
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2021, 5, 10, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.InfoPanel, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2020, 6, 1, 5, 30, 45, DateTimeKind.Unspecified) });
            _mockWebsiteTourUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUser() { LogOnCount = 222, CreateDate = new DateTime(2020, 6, 1, 5, 30, 45, DateTimeKind.Unspecified), LastLogIn = new DateTime(2021, 6, 11, 5, 30, 45, DateTimeKind.Unspecified), UserID = 1 });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(infoPanelClickEventCount);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.InfoPanel, new DateTime(2021, 5, 10, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour with inactive tour
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfInfoPanelWithInactiveTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns((WebsiteTour)null);
            const bool expected = false;

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.InfoPanel, new DateTime(2021, 5, 10, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour With previous tour has completed for new user when autoTrigger of academic bookshop set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsPreviousTourCheckForAutoTriggerTourOfAcademicBookshopBasicForNotCompletedPreviousTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshopBasic, AutoTrigger = true, IsNewFeature = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshop, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 4, 7, 30, 45, DateTimeKind.Unspecified) }).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 4, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true, StartDate = new DateTime(2022, 6, 20, 7, 30, 45, DateTimeKind.Unspecified) });

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AcademicBookshopBasic, new DateTime(2022, 5, 20, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour With previous tour has disable tour when autoTrigger of academic bookshop set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsPreviousTourCheckForAutoTriggerTourOfAcademicBookshopBasicForDisablePreviousTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshopBasic, AutoTrigger = true, IsNewFeature = true }).Returns((WebsiteTour)null);
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 4, 7, 30, 45, DateTimeKind.Unspecified) });

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AcademicBookshopBasic, new DateTime(2022, 6, 27, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour With previous tour has completed on same day and when autoTrigger of academic bookshop on next day(s). 
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsPreviousTourCheckForAutoTriggerTourOfAcademicBookshopBasicForPreviousCompletedTodayAndTriggerNextDayTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshopBasic, AutoTrigger = true, IsNewFeature = true })
            .Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshop, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 4, 7, 30, 45, DateTimeKind.Unspecified) })
            .Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 4, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true, StartDate = new DateTime(2022, 6, 20, 7, 30, 45, DateTimeKind.Unspecified), EndDate = new DateTime(2022, 6, 20, 7, 30, 45, DateTimeKind.Unspecified) });

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AcademicBookshopBasic, new DateTime(2022, 6, 27, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method for IsAutoTriggerTour for new user when autoTrigger of academic bookshop set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourOfAcademicBookshopBasicForNewUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshopBasic, AutoTrigger = true, IsNewFeature = false });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 4, 7, 30, 45, DateTimeKind.Unspecified) });

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AcademicBookshopBasic, new DateTime(2022, 5, 20, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method for IsNewFeature for all students when new feature of academic bookshop set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsNewFeatureTourOfAcademicBookshopBasicForAllStudentsTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshopBasic, AutoTrigger = false, IsNewFeature = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshop, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 4, 7, 30, 45, DateTimeKind.Unspecified) }).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 4, 7, 30, 45, DateTimeKind.Unspecified) , HasRecord = false});

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AcademicBookshopBasic, new DateTime(2022, 5, 20, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method for IsNewFeature for the users when new feature of academic bookshop set for tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsNewFeatureTourOfAcademicBookshopBasicForIsPreviousTourCheckForAutoTriggerTourTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.SetupSequence(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshopBasic, AutoTrigger = false, IsNewFeature = true }).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2022, 5, 5, 2, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.AcademicBookshop, AutoTrigger = true });
            _mockWebsiteTourVisitRepository.SetupSequence(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 4, 7, 30, 45, DateTimeKind.Unspecified) }).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2022, 5, 10, 7, 30, 45, DateTimeKind.Unspecified), StartDate = new DateTime(2022, 5, 10, 7, 30, 45, DateTimeKind.Unspecified), EndDate = new DateTime(2022, 5, 10, 7, 30, 45, DateTimeKind.Unspecified), HasRecord = true });

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.AcademicBookshopBasic, new DateTime(2022, 5, 20, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method IsAutoTriggerTour for justi bot feature tour
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAutoTriggerTourForJustiBotFeatureTest()
        {
            //Arrange
            const int userId = 1;
            _mockWebsiteTourRepository.Setup(x => x.GetActiveTourByCode(It.IsAny<string>())).Returns(new WebsiteTour { Id = 1, StartDate = new DateTime(2023, 5, 5, 3, 23, 45, DateTimeKind.Unspecified), Code = WebsiteTourCode.JustiBot, AutoTrigger = true, IsNewFeature = true });
            _mockWebsiteTourVisitRepository.Setup(x => x.GetVisitByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(new WebsiteTourVisitDTO { UserCreatedOn = new DateTime(2023, 5, 4, 7, 30, 45, DateTimeKind.Unspecified) });

            //Act
            var actual = _target.IsAutoTriggerTour(userId, WebsiteTourCode.JustiBot, new DateTime(2023, 5, 20, 3, 23, 45, DateTimeKind.Unspecified));

            //Assert
            Assert.IsTrue(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the tours.
        /// </summary>
        /// <value>
        /// The tours.
        /// </value>
        private static ICollection<WebsiteTourDTO> Tours => new List<WebsiteTourDTO>
        {
            new WebsiteTourDTO {Code = "MAIN_PAGE", Category = "GENERAL", TourVisitStartDate = DateTime.Now, TourVisitEndDate = null}
        };

        /// <summary>
        /// Gets the search tours.
        /// </summary>
        /// <value>
        /// The tours.
        /// </value>
        private static ICollection<WebsiteTourDTO> SearchTours => new List<WebsiteTourDTO>
        {
            new WebsiteTourDTO {Category = WebsiteTourCategory.Search, Code = "SEARCH"},
            new WebsiteTourDTO {Category = WebsiteTourCategory.Search, Code = "ADVANCED_SEARCH"}
        };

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
                Id = 1, Code = "MAIN_PAGE", StartDate = new DateTime(2018, 07, 31, 00, 00, 00, DateTimeKind.Unspecified),
                Category =  "GENERAL", IsNewFeature= false, AutoTrigger= false,
                IsEnabled= true
            }
        };

        /// <summary>
        /// Gets the website tour.
        /// </summary>
        /// <value>
        /// The website tour.
        /// </value>
        private static Model.BusinessModel.Content.WebsiteTour WebsiteTour => new Model.BusinessModel.Content.WebsiteTour
        {
            Id = 1,
            Code = "MAIN_PAGE",
            StartDate = new DateTime(2018, 07, 12, 00, 00, 00, DateTimeKind.Unspecified),
            Category = "GENERAL",
            Title = "Basis",
            IsNewFeature = false,
            AutoTrigger = false,
            IsEnabled = true,
            Description = "Een introductie van de basis functies.",
            LogOnUserId = 1
        };

        #endregion
    }
}