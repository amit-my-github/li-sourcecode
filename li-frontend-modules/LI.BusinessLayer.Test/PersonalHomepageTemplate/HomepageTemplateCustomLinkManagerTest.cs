using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Custom link template manager test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateCustomLinkManagerTest:TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateCustomLinkManager _target;

        /// <summary>
        /// The mock custom link repository
        /// </summary>
        private Mock<IHomepageTemplateCustomLinkRepository> _mockHomepageTemplateCustomLinkRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
             InitializeTest();
            _mockHomepageTemplateCustomLinkRepository = new Mock<IHomepageTemplateCustomLinkRepository>();
            _mockHomepageTemplateCustomLinkRepository.SetupAllProperties();
            _target = new HomepageTemplateCustomLinkManager(SubSiteCode.LegalIntelligence, _mockHomepageTemplateCustomLinkRepository.Object)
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
        /// Scenario: User wants save the custom link but passes null as argument
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void SaveNullTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: User wants save the custom link
        /// Expectation: Result should not be null and returns Success as status
        /// </summary>
        [TestMethod]
        public void SaveSuccessTest()
        {
            //Arrange
            _mockHomepageTemplateCustomLinkRepository.Setup(x => x.Save(It.IsAny<Data.Entity.HomepageTemplateCustomLink>()));

            //Act
            var actual = _target.Save(CustomLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: User wants save the custom link but total count increased to the maximum allowed limit
        /// Expectation: Result should not be null and returns CustomLinkMaximumLimitReached as status
        /// </summary>
        [TestMethod]
        public void SaveCustomLinkMaximumLimitReachedTest()
        {
            //Arrange
            _mockHomepageTemplateCustomLinkRepository.Setup(x => x.GetCountByTemplateId(It.IsAny<int>())).Returns(150);

            //Act
            var actual = _target.Save(CustomLinkRequestForMaximumRiched);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.CustomLinkMaximumLimitReached, actual);
        }


        /// <summary>
        /// Scenario: User wants delete the custom link but passes null as argument
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void DeleteNullTest()
        {
            //Act
            var actual = _target.Delete(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: User wants delete the custom link
        /// Expectation: Result should not be null and return Success as status
        /// </summary>
        [TestMethod]
        public void DeleteSuccessTest()
        {
            //Arrange
            _mockHomepageTemplateCustomLinkRepository.Setup(x => x.Delete(It.IsAny<long>()));

            //Act
            var actual = _target.Delete(CustomLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: User wants to get all the saved custom links
        /// Expectation: Result should not be null and returns all the custom links
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateCustomLinkListTest()
        {
            //Arrange
            const int homepageTemplateId = 114754;
            _mockHomepageTemplateCustomLinkRepository.Setup(x => x.GetCustomLinks(It.IsAny<int>())).Returns(HomepageTemplateCustomLinks);

            //Act
            var actual = _target.GetCustomLinks(homepageTemplateId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(HomepageTemplateCustomLinks.ElementAt(0).Id, actual.ElementAt(0).Id);
            Assert.AreEqual(HomepageTemplateCustomLinks.ElementAt(0).Name, actual.ElementAt(0).Name);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the homepage custom links.
        /// </summary>
        /// <value>
        /// The homepage custom links.
        /// </value>
        private static ICollection<HomepageTemplateCustomLinkDTO> HomepageTemplateCustomLinks
        {
            get
            {
                return new List<HomepageTemplateCustomLinkDTO>
                {
                    new HomepageTemplateCustomLinkDTO {Id = 1, HomepageTemplateId = 156, Name = "ABC", Url = "https://www.abc.com"},
                    new HomepageTemplateCustomLinkDTO {Id = 1, HomepageTemplateId=5, Name = "XYZ", Url = "https://www.xyz.com"}
                };
            }
        }

        /// <summary>
        /// Gets the custom link request.
        /// </summary>
        /// <value>
        /// The custom link request.
        /// </value>
        private static CustomLinkTemplateRequest CustomLinkRequest
        {
            get { return new CustomLinkTemplateRequest { Id = 1, Name = "Dossier", Url = "https://www.qwe.com" }; }
        }

        /// <summary>
        /// Gets the custom link request.
        /// </summary>
        /// <value>
        /// The custom link request.
        /// </value>
        private static CustomLinkTemplateRequest CustomLinkRequestForMaximumRiched
        {
            get { return new CustomLinkTemplateRequest { Id = 1, Name = "Dossier", Url = "https://www.qwe.com", HomepageTemplateId = 255}; }
        }

        #endregion

    }
}
