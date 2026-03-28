using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier tag management test class.
    /// </summary>
    [TestClass]
    public class DossierTagManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierTagManagement _target;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private Mock<IDossierRepository> _dossierRepository;

        /// <summary>
        /// The dossier tag repository
        /// </summary>
        private Mock<IDossierTagRepository> _dossierTagRepository;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The dossier tag mapping repository
        /// </summary>
        private Mock<IDossierTagMappingRepository> _dossierTagMappingRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _userPreferencesRepository;

        /// <summary>
        /// The dossier widget manager
        /// </summary>
        private Mock<IDossierWidgetManager> _dossierWidgetManager;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _dossierRepository = new Mock<IDossierRepository>();
            _dossierTagRepository = new Mock<IDossierTagRepository>();
            _dossierTagMappingRepository = new Mock<IDossierTagMappingRepository>();
            _userPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _dossierWidgetManager = new Mock<IDossierWidgetManager>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new DossierTagManagement(subSiteCode, _mockDossierAuthorization.Object, _dossierRepository.Object, _dossierTagRepository.Object, _dossierTagMappingRepository.Object, _userPreferencesRepository.Object, _dossierWidgetManager.Object)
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
        /// Scenario: Test get dossier tags.
        /// Expectation: Returns dossier tags in response. 
        /// </summary>
        [TestMethod]
        public void GetTagsTest()
        {
            //Arrange
            const long dossierId = 9623;
            const int userId = 11109;
            const string dossierName = "Test";
            var expextedTags = new Collection<DossierTags> {new DossierTags {Id = 404, IsSelected = true, Name = "T3"}, new DossierTags {Id = 405, IsSelected = null, Name = "T2"}};
            _dossierRepository.Setup(x => x.GetDossierName(It.IsAny<long>())).Returns(dossierName);
            _dossierTagRepository.Setup(x => x.GetTagsByUserId(It.IsAny<int>(), It.IsAny<long>())).Returns(DossierTags);
            _dossierTagRepository.Setup(x => x.GetTagsIdByDossierId(It.IsAny<long>())).Returns(TagsId);

            //Act
            var actual = _target.GetTags(dossierId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Name);
            Assert.IsNotNull(actual.Tags);
            Assert.AreNotEqual(0, actual.Tags.Count);
            Assert.AreEqual(dossierName, actual.Name);
            Assert.AreEqual(2, actual.Tags.Count);
            CollectionAssert.AreEqual(expextedTags.Select(x => x.Id).ToList(), actual.Tags.Select(x => x.Id).ToList());
            CollectionAssert.AreEqual(expextedTags.Select(x => x.Name).ToList(), actual.Tags.Select(x => x.Name).ToList());
            CollectionAssert.AreEqual(expextedTags.Select(x => x.IsSelected).ToList(), actual.Tags.Select(x => x.IsSelected).ToList());
        }

        /// <summary>
        /// Scenario: Test save dossier tag for authorization fail.
        /// Expectation: Returns a message for no access.
        /// </summary>
        [TestMethod]
        public void SaveForAuthorizationTest()
        {
            //Arrange
            var dossierTagRequest = new DossierTagRequest
            {
                UserId = 1,
                DossierId = 9519
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(dossierTagRequest.UserId, new List<long> {dossierTagRequest.DossierId}, DossierAuthorizationMode.WriteAccess)).Returns(false);

            //Act
            var actual = _target.Save(dossierTagRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test save dossier tag for null request.
        /// Expectation: Returns a message for no access.
        /// </summary>
        [TestMethod]
        public void SaveTagForNullRequestTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }


        /// <summary>
        /// Scenario: Test save dossier tag.
        /// Expectation: Returns status success.
        /// </summary>
        [TestMethod]
        public void SaveTagTest()
        {
            //Arrange
            var dossierTagRequest = new DossierTagRequest
            {
                UserId = 1,
                DossierId = 9519,
                Tags = Tags,
                SelectedTags = new List<int>()
            };
            var homepageDossier = new HomepageDossier
            {
                UserId = 1,
                DossierId = 9519,
                SubDossierDocId = null,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(dossierTagRequest.UserId, new List<long> { dossierTagRequest.DossierId }, DossierAuthorizationMode.WriteAccess)).Returns(true);
            _dossierTagMappingRepository.Setup(x => x.RemoveDossierTagsMapping(It.IsAny<long>()));
            _userPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _dossierWidgetManager.Setup(x => x.AddUnpinnedDossier(homepageDossier));
            _dossierTagRepository.Setup(x => x.GetTags(Tags)).Returns(DossierTag);
            _dossierTagMappingRepository.Setup(x => x.CreateMapping(new List<int> { 1 }, It.IsAny<int>(), It.IsAny<long>()));
            _dossierTagMappingRepository.Setup(x => x.Save(Tags, It.IsAny<int>(), It.IsAny<long>()));

            //Act
            var actual = _target.Save(dossierTagRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test save dossier tag with no existing dossier tag in db.
        /// Expectation: Returns status success.
        /// </summary>
        [TestMethod]
        public void SaveTagWithNoExistingTagTest()
        {
            //Arrange
            var dossierTagRequest = new DossierTagRequest
            {
                UserId = 1,
                DossierId = 9519,
                Tags = Tags,
                SelectedTags = new List<int>()
            };
            var homepageDossier = new HomepageDossier
            {
                UserId = 1,
                DossierId = 9519,
                SubDossierDocId = null,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(dossierTagRequest.UserId, new List<long> { dossierTagRequest.DossierId }, DossierAuthorizationMode.WriteAccess)).Returns(true);
            _dossierTagMappingRepository.Setup(x => x.RemoveDossierTagsMapping(It.IsAny<long>()));
            _userPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _dossierWidgetManager.Setup(x => x.AddUnpinnedDossier(homepageDossier));
            _dossierTagRepository.Setup(x => x.GetTags(Tags)).Returns(new List<DossierTag>());
            _dossierTagMappingRepository.Setup(x => x.CreateMapping(new List<int> { 1 }, It.IsAny<int>(), It.IsAny<long>()));
            _dossierTagMappingRepository.Setup(x => x.Save(Tags, It.IsAny<int>(), It.IsAny<long>()));

            //Act
            var actual = _target.Save(dossierTagRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test save dossier tag when we have already selected tags.
        /// Expectation: Returns status success.
        /// </summary>
        [TestMethod]
        public void SaveTagWithSelectedTagsTest()
        {
            //Arrange
            var dossierTagRequest = new DossierTagRequest
            {
                UserId = 1,
                DossierId = 9519,
                Tags = Tags,
                SelectedTags = new List<int> { 80, 82 }
            };
            var homepageDossier = new HomepageDossier
            {
                UserId = 1,
                DossierId = 9519,
                SubDossierDocId = null,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(dossierTagRequest.UserId, new List<long> { dossierTagRequest.DossierId }, DossierAuthorizationMode.WriteAccess)).Returns(true);
            _dossierTagRepository.Setup(x => x.GetTagsIdByDossierId(dossierTagRequest.DossierId)).Returns(DossierTagsId);
            _dossierTagMappingRepository.Setup(x => x.RemoveDossierTagsMapping(It.IsAny<long>()));
            _userPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _dossierWidgetManager.Setup(x => x.AddUnpinnedDossier(homepageDossier));
            _dossierTagRepository.Setup(x => x.GetTags(Tags)).Returns(new List<DossierTag>());
            _dossierTagMappingRepository.Setup(x => x.CreateMapping(new List<int> { 1 }, It.IsAny<int>(), It.IsAny<long>()));
            _dossierTagMappingRepository.Setup(x => x.Save(Tags, It.IsAny<int>(), It.IsAny<long>()));

            //Act
            var actual = _target.Save(dossierTagRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test save dossier tag when we the given tag is already there in database.
        /// Expectation: Returns status success but it does not save the tag because it is already there in database.
        /// </summary>
        [TestMethod]
        public void SaveTagWithoutNewTagTest()
        {
            //Arrange
            var dossierTagRequest = new DossierTagRequest
            {
                UserId = 1,
                DossierId = 9519,
                Tags = ExistingTag,
                SelectedTags = new List<int>()
            };
            var homepageDossier = new HomepageDossier
            {
                UserId = 1,
                DossierId = 9519,
                SubDossierDocId = null,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(dossierTagRequest.UserId, new List<long> { dossierTagRequest.DossierId }, DossierAuthorizationMode.WriteAccess)).Returns(true);
            _dossierTagMappingRepository.Setup(x => x.RemoveDossierTagsMapping(It.IsAny<long>()));
            _userPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _dossierWidgetManager.Setup(x => x.AddUnpinnedDossier(homepageDossier));
            _dossierTagRepository.Setup(x => x.GetTags(ExistingTag)).Returns(DossierTag);
            _dossierTagMappingRepository.Setup(x => x.CreateMapping(new List<int> { 1 }, It.IsAny<int>(), It.IsAny<long>()));

            //Act
            var actual = _target.Save(dossierTagRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier tags.
        /// </summary>
        /// <value>
        /// The dossier tags.
        /// </value>
        private static ICollection<DossierTagMappingDTO> DossierTags => new List<DossierTagMappingDTO>
        {
            new DossierTagMappingDTO {ID = 404, TagName = "T3"},
            new DossierTagMappingDTO {ID = 405, TagName = "T2"}
        };

        /// <summary>
        /// Gets the tags identifier.
        /// </summary>
        /// <value>
        /// The tags identifier.
        /// </value>
        private static ICollection<int> TagsId => new List<int>
        {
            1, 404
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
        /// Gets the dossier tag.
        /// </summary>
        /// <value>
        /// The dossier tag.
        /// </value>
        private static ICollection<DossierTag> DossierTag => new List<DossierTag>
        {
            new DossierTag {ID = 404, TagName = "T3"}
        };

        private static ICollection<int> DossierTagsId => new List<int>
        {
            1, 3
        };

        /// <summary>
        /// Gets the existing tag.
        /// </summary>
        /// <value>
        /// The existing tag.
        /// </value>
        private static ICollection<string> ExistingTag => new List<string>
        {
            "T3"
        };

        #endregion
    }
}
