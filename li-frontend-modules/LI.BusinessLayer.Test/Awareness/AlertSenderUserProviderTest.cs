using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert sender user provider test class
    /// </summary>
    [TestClass]
    public class AlertSenderUserProviderTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSenderUserProvider _target;

        /// <summary>
        /// The alert sender unit of work
        /// </summary>
        private IAlertSenderUnitOfWork _alertSenderUnitOfWork;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock dossier header repository
        /// </summary>
        private Mock<IDossierHeaderRepository> _mockDossierHeaderRepository;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockDossierHeaderRepository = new Mock<IDossierHeaderRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _alertSenderUnitOfWork = new AlertSenderUnitOfWork(_mockDossierDocRepository.Object, _mockDossierNoteRepository.Object, _mockAppUserRepository.Object, _mockDossierHeaderRepository.Object, _mockAwarenessSentRepository.Object, _mockUserPreferencesRepository.Object, _mockCompanyRepository.Object);
            _target = new AlertSenderUserProvider(SubSiteCode.LegalIntelligence,  _alertSenderUnitOfWork)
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
            _target = null;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Scenario: Method for verifying the user preferences. 
        /// Expectation: Expected user preference for alert processing should note be null. 
        ///</summary>
        [TestMethod]
        public void GetUserPreferenceForCombinedEmailTest()
        {
            //Arrange
            _mockUserPreferencesRepository.Setup(x => x.GetUserPreferenceForCombinedEmail(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetUserPreferenceForCombinedEmail(11810);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual, "User preference for combined alert is not same");

        }

        /// <summary>
        /// Scenario: Method for verifying the user details based on userid. 
        /// Expectation: Expected user details of specific user for alert processing should note be null. 
        ///</summary>
        [TestMethod]
        public void GetUserDetailsForAlertTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { UserID = 1, FullName = "Harshad Rathod", Email = "harshad.rathod@gatewaytechnolabs.co.in", CompanyName = "test", CompID = 526 });

            //Act
            var actual = _target.GetUserDetailsForAlert(11810);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.UserID, "user id is not same");
            Assert.AreEqual("Harshad Rathod", actual.FullName, "user id is not same");
            Assert.AreEqual("harshad.rathod@gatewaytechnolabs.co.in", actual.Email, "user email is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying user list from solr.
        /// Expectation: Expected user list should not be null.
        /// </summary>
        [TestMethod]
        public void GetUserIdsTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentAlerts(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>())).Returns(new List<AwarenessSent>
            {
                new AwarenessSent {UserId = 1001},
                new AwarenessSent {UserId = 1002},
                new AwarenessSent {UserId = 1003},
                new AwarenessSent {UserId = 1004}
            });

            //Act
            var actual = _target.GetUserIds(null, new Collection<int> { 101 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
            var users = (List<int>)actual;
            Assert.AreEqual(1001, users[0]);
            Assert.AreEqual(1002, users[1]);
            Assert.AreEqual(1003, users[2]);
            Assert.AreEqual(1004, users[3]);
        }

        /// <summary>
        /// Scenario: Request to check if give company exist 
        /// Expectation: it should return true
        /// </summary>
        [TestMethod]
        public void IsValidCompanyForAlertProcessTest()
        {
            //Arrange
            const bool expected = true;
            _mockCompanyRepository.Setup(x => x.IsValidCompanyForAlertProcess(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsValidCompanyForAlertProcess(1);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
        
    }
}