using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert tag management test class.
    /// </summary>
    [TestClass]
    public class AlertTagManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertTagManagement _target;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The alert tag repository
        /// </summary>
        private Mock<IAlertTagRepository> _alertTagRepository;

        /// <summary>
        /// The alert tag mapping repository
        /// </summary>
        private Mock<IAlertTagMappingRepository> _alertTagMappingRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _userPreferencesRepository;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _awarenessWidgetManager;

        /// <summary>
        /// The alert repository
        /// </summary>
        private Mock<IAlertRepository> _alertRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _alertTagRepository = new Mock<IAlertTagRepository>();
            _alertTagMappingRepository = new Mock<IAlertTagMappingRepository>();
            _userPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _awarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _alertRepository = new Mock<IAlertRepository>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new AlertTagManagement(subSiteCode, _mockAlertAuthorization.Object, _alertTagRepository.Object, _alertTagMappingRepository.Object, _userPreferencesRepository.Object, _awarenessWidgetManager.Object, _alertRepository.Object)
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
        /// Scenario: Test save alert tag for authorization fail.
        /// Expectation: Returns a message for no access.
        /// </summary>
        [TestMethod]
        public void SaveTagForAuthorizationTest()
        {
            //Arrange
            var alertTagRequest = new AlertTagRequest
            {
                UserId = 1,
                AlertId = 9519
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(alertTagRequest.UserId, new List<int> { alertTagRequest.AlertId }, AlertAuthorizationMode.WriteAccess)).Returns(false);

            //Act
            var actual = _target.Save(alertTagRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test save alert tag for null request.
        /// Expectation: Returns a message for no access.
        /// </summary>
        [TestMethod]
        public void SaveTagForNullRequestTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test save alert tag.
        /// Expectation: Returns status success.
        /// </summary>
        [TestMethod]
        public void SaveTagTest()
        {
            //Arrange
            var alertTagRequest = new AlertTagRequest
            {
                UserId = 1,
                AlertId = 9519,
                Tags = Tags,
                SelectedTags = new List<int>()
            };
            var homepageAwareness = new HomepageAwareness
            {
                UserId = 1,
                AwarenessId = 9519,
                AwarenessType = AwarenessFixFilterType.Alert,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(alertTagRequest.UserId, new List<int> { alertTagRequest.AlertId }, AlertAuthorizationMode.WriteAccess)).Returns(true);
            _alertTagRepository.Setup(x => x.GetTagsIdByAlertId(alertTagRequest.AlertId)).Returns(AlertTagsId);
            _alertTagMappingRepository.Setup(x => x.RemoveAllAlertTagsMapping(It.IsAny<int>()));
            _userPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _awarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(homepageAwareness, false));
            _alertTagRepository.Setup(x => x.GetTags(Tags)).Returns(AlertTag);
            _alertTagMappingRepository.Setup(x => x.CreateMapping(new List<int> { 1 }, It.IsAny<int>(), It.IsAny<int>()));
            _alertTagMappingRepository.Setup(x => x.Save(Tags, It.IsAny<int>(), It.IsAny<int>()));

            //Act
            var actual = _target.Save(alertTagRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test save alert tag with no existing alert tag in db.
        /// Expectation: Returns status success.
        /// </summary>
        [TestMethod]
        public void SaveTagWithNoExistingTagTest()
        {
            //Arrange
            var alertTagRequest = new AlertTagRequest
            {
                UserId = 1,
                AlertId = 9519,
                Tags = Tags,
                SelectedTags = new List<int>()
            };
            var homepageAwareness = new HomepageAwareness
            {
                UserId = 1,
                AwarenessId = 9519,
                AwarenessType = AwarenessFixFilterType.Alert,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(alertTagRequest.UserId, new List<int> { alertTagRequest.AlertId }, AlertAuthorizationMode.WriteAccess)).Returns(true);
            _alertTagRepository.Setup(x => x.GetTagsIdByAlertId(alertTagRequest.AlertId)).Returns(AlertTagsId);
            _alertTagMappingRepository.Setup(x => x.RemoveAllAlertTagsMapping(It.IsAny<int>()));
            _userPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _awarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(homepageAwareness, false));
            _alertTagRepository.Setup(x => x.GetTags(Tags)).Returns(new List<AlertTag>());
            _alertTagMappingRepository.Setup(x => x.CreateMapping(new List<int> { 1 }, It.IsAny<int>(), It.IsAny<int>()));
            _alertTagMappingRepository.Setup(x => x.Save(Tags, It.IsAny<int>(), It.IsAny<int>()));

            //Act
            var actual = _target.Save(alertTagRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test save alert tag when we have already selected tags.
        ///  Expectation: Returns status success.
        /// </summary>
        [TestMethod]
        public void SaveTagWithSelectedTagsTest()
        {
            //Arrange
            var alertTagRequest = new AlertTagRequest
            {
                UserId = 1,
                AlertId = 9519,
                Tags = Tags,
                SelectedTags = new List<int> { 80, 82 }
            };
            var homepageAwareness = new HomepageAwareness
            {
                UserId = 1,
                AwarenessId = 9519,
                AwarenessType = AwarenessFixFilterType.Alert,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(alertTagRequest.UserId, new List<int> { alertTagRequest.AlertId }, AlertAuthorizationMode.WriteAccess)).Returns(true);
            _alertTagRepository.Setup(x => x.GetTagsIdByAlertId(alertTagRequest.AlertId)).Returns(AlertTagsId);
            _alertTagMappingRepository.Setup(x => x.RemoveAllAlertTagsMapping(It.IsAny<int>()));
            _userPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _awarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(homepageAwareness, false));
            _alertTagRepository.Setup(x => x.GetTags(Tags)).Returns(new List<AlertTag>());
            _alertTagMappingRepository.Setup(x => x.CreateMapping(new List<int> { 1 }, It.IsAny<int>(), It.IsAny<int>()));
            _alertTagMappingRepository.Setup(x => x.Save(Tags, It.IsAny<int>(), It.IsAny<int>()));

            //Act
            var actual = _target.Save(alertTagRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test get alert tags.
        /// Expectation: Returns alert tag response with status success. 
        /// </summary>
        [TestMethod]
        public void GetAlertTagsTest()
        {
            //Arrange
            const int alertId = 9623;
            const int userId = 11109;
            const string alertName = "abc";
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.WriteAccess)).Returns(true);
            _alertRepository.Setup(x => x.GetAlertName(It.IsAny<int>())).Returns(alertName);
            _alertTagRepository.Setup(x => x.GetTagsByUserId(It.IsAny<int>())).Returns(AlertTags);
            _alertTagRepository.Setup(x => x.GetTagsIdByAlertId(It.IsAny<int>())).Returns(TagsId);

            //Act
            var actual = _target.GetAlertTags(alertId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Name);
            Assert.IsNotNull(actual.Tags);
            Assert.AreNotEqual(0, actual.Tags.Count);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test get alert tags with invalid data.
        /// Expectation: Returns alert tag response with status no access. 
        /// </summary>
        [TestMethod]
        public void GetAlertTagsAuthorizationTest()
        {
            //Arrange
            const int alertId = 9624543;
            const int userId = 11109;
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.WriteAccess)).Returns(false);

            //Act
            var actual = _target.GetAlertTags(alertId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Name);
            Assert.AreEqual(0, actual.Tags.Count);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert tags identifier.
        /// </summary>
        /// <value>
        /// The alert tags identifier.
        /// </value>
        private static ICollection<int> AlertTagsId => new List<int>
        {
            1, 3
        };

        /// <summary>
        /// Gets the tags.
        /// </summary>
        /// <value>
        /// The tags.
        /// </value>
        private static ICollection<string> Tags => new List<string>
        {
            "Hello"
        };

        /// <summary>
        /// Gets the alert tag.
        /// </summary>
        /// <value>
        /// The alert tag.
        /// </value>
        private static ICollection<AlertTag> AlertTag => new List<AlertTag>
        {
            new AlertTag {ID = 174, TagName = "T3"}
        };

        /// <summary>
        /// Gets the alert tags.
        /// </summary>
        /// <value>
        /// The alert tags.
        /// </value>
        private static ICollection<AlertTagMappingDTO> AlertTags => new List<AlertTagMappingDTO>
        {
            new AlertTagMappingDTO {ID = 174, TagName = "T3"},
            new AlertTagMappingDTO {ID = 175, TagName = "T2"}
        };

        /// <summary>
        /// Gets the tags identifier.
        /// </summary>
        /// <value>
        /// The tags identifier.
        /// </value>
        private static ICollection<int> TagsId => new List<int>
        {
            1, 174
        };

        #endregion
    }
}
