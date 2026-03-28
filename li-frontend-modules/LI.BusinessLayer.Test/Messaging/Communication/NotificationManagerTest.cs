using LI.BusinessLayer.Messaging.Communication;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Messaging.Communication;
using LI.Model.BusinessModel.Messaging.Communication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Messaging.Communication
{
    /// <summary>
    /// Notification manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class NotificationManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INotificationManager _target;

        /// <summary>
        /// The mock notification repository
        /// </summary>
        private Mock<INotificationRepository> _mockNotificationRepository;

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
            _mockNotificationRepository = new Mock<INotificationRepository>();
            _target = new NotificationManager(SubSiteCode.LegalIntelligence, _mockNotificationRepository.Object)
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
        /// Scenario: Test "AddNewsNotification" method. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddNewsNotificationTest()
        {
            //Arrange
            var userIds = new List<int> { 1, 2 };
            _mockNotificationRepository.Setup(x => x.Add(It.IsAny<ICollection<Notification>>())).Verifiable();

            //Act
            _target.AddNewsNotification(userIds);

            //Assert
            _mockNotificationRepository.Verify(x => x.Add(It.IsAny<ICollection<Notification>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "AddNewsNotification" method. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddNewsNotificationWithoutUserIdsTest()
        {
            //Act
            _target.AddNewsNotification(new List<int>());

            //Assert
            _mockNotificationRepository.Verify(x => x.Add(It.IsAny<ICollection<Notification>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "AddCitationDossierNotification" method. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddCitationDossierNotificationTest()
        {
            //Arrange
            var requestData = new NotificationData { DossierId = 1, DossierName = "D1" };
            _mockNotificationRepository.Setup(x => x.Add(It.IsAny<ICollection<Notification>>())).Verifiable();

            //Act
            _target.AddCitationDossierNotification(1, requestData);

            //Assert
            _mockNotificationRepository.Verify(x => x.Add(It.IsAny<ICollection<Notification>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "AddCitationDossierNotification" method with null request. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddCitationDossierNotificationWithNullRequestTest()
        {
            //Act
            _target.AddCitationDossierNotification(0, null);

            //Assert
            _mockNotificationRepository.Verify(x => x.Add(It.IsAny<ICollection<Notification>>()), Times.Never);
        }

        #endregion
    }
}
