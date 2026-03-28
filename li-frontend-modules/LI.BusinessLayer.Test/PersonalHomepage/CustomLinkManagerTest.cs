using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Custom link manager test class
    /// </summary>
    [TestClass]
    public class CustomLinkManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomLinkManager _target;

        /// <summary>
        /// The mock custom link repository
        /// </summary>
        private Mock<IHomepageCustomLinkRepository> _mockCustomLinkRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock log
        /// </summary>
        private Mock<ILogger> _mockLog;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCustomLinkRepository = new Mock<IHomepageCustomLinkRepository>();
            _mockCustomLinkRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLog = new Mock<ILogger>();
            _target = new CustomLinkManager(SubSiteCode.LegalIntelligence, _mockSubSiteInformation.Object, _mockLog.Object, _mockCustomLinkRepository.Object)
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
        /// Scenario: User wants to edit the custom link and get the detail of the custom link but passes zero as userid or custom link id
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetCustomLinkDetailNullTest()
        {
            //Act
            var actual = _target.GetCustomLinkDetail(0, 0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: User wants to edit the custom link and get the detail of the custom link
        /// Expectation: Result should not be null and gets the detail of the custom link
        /// </summary>
        [TestMethod]
        public void GetCustomLinkDetailTest()
        {
            //Arrange
            const int userId = 114754;
            const long customLinkId = 1;
            var homepageCustomLinkDTO = new HomepageCustomLinkDTO { Id = 1, Name = "Bookmark", Url = "https://www.abc.com" };
            _mockCustomLinkRepository.Setup(x => x.GetCustomLinkDetail(It.IsAny<int>(), It.IsAny<long>())).Returns(homepageCustomLinkDTO).Verifiable();

            //Act
            var actual = _target.GetCustomLinkDetail(userId, customLinkId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(homepageCustomLinkDTO.Id, actual.Id);
            Assert.AreEqual(homepageCustomLinkDTO.Name, actual.Name);
            Assert.AreEqual(homepageCustomLinkDTO.Url, actual.Url);
        }

        /// <summary>
        /// Scenario: User wants to get all the saved custom links but passes zero as userId
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetCustomLinksByUserIdNullTest()
        {
            //Act
            var actual = _target.GetCustomLinksByUserId(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: User wants to get all the saved custom links
        /// Expectation: Result should not be null and returns all the custom links
        /// </summary>
        [TestMethod]
        public void GetCustomLinksByUserIdTest()
        {
            //Arrange
            const int userId = 114754;
            _mockCustomLinkRepository.Setup(x => x.GetCustomLinksByUserId(It.IsAny<int>())).Returns(HomepageCustomLinks);

            //Act
            var actual = _target.GetCustomLinksByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(HomepageCustomLinks.ElementAt(0).Id, actual.ElementAt(0).Id);
            Assert.AreEqual(HomepageCustomLinks.ElementAt(0).Name, actual.ElementAt(0).Name);
            Assert.AreEqual(HomepageCustomLinks.ElementAt(0).Url, actual.ElementAt(0).Url);
            Assert.AreEqual(HomepageCustomLinks.ElementAt(1).Id, actual.ElementAt(1).Id);
            Assert.AreEqual(HomepageCustomLinks.ElementAt(1).Name, actual.ElementAt(1).Name);
            Assert.AreEqual(HomepageCustomLinks.ElementAt(1).Url, actual.ElementAt(1).Url);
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
        /// Expectation: Result should not be null and return NotFound as status
        /// </summary>
        [TestMethod]
        public void DeleteNotFoundTest()
        {
            //Arrange
            _mockCustomLinkRepository.Setup(x => x.DeleteByCustomLinkId(It.IsAny<int>(), It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.Delete(CustomLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: User wants delete the custom link
        /// Expectation: Result should not be null and return Success as status
        /// </summary>
        [TestMethod]
        public void DeleteSuccessTest()
        {
            //Arrange
            _mockCustomLinkRepository.Setup(x => x.DeleteByCustomLinkId(It.IsAny<int>(), It.IsAny<long>())).Returns(true);
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            
            //Act
            var actual = _target.Delete(CustomLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLog.Verify();
        }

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
        /// Scenario: User wants save the custom link but total count increased to the maximum allowed limit
        /// Expectation: Result should not be null and returns CustomLinkMaximumLimitReached as status
        /// </summary>
        [TestMethod]
        public void SaveCustomLinkMaximumLimitReachedTest()
        {
            //Arrange
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(ConfigurationParameter.MaximumCustomLinksOnHomepage);

            //Act
            var actual = _target.Save(CustomLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.CustomLinkMaximumLimitReached, actual);
        }

        /// <summary>
        /// Scenario: User wants save the custom link
        /// Expectation: Result should not be null and returns Success as status
        /// </summary>
        [TestMethod]
        public void SaveSuccessTest()
        {
            //Arrange
            _mockCustomLinkRepository.Setup(x => x.GetCountByUserId(It.IsAny<int>())).Returns(ConfigurationParameter.MaximumCustomLinksOnHomepage - 1);
            _mockCustomLinkRepository.Setup(x => x.Save(It.IsAny<Data.Entity.HomepageCustomLink>()));
            _mockLog.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            
            //Act
            var actual = _target.Save(CustomLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLog.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the homepage custom links.
        /// </summary>
        /// <value>
        /// The homepage custom links.
        /// </value>
        private static ICollection<HomepageCustomLinkDTO> HomepageCustomLinks
        {
            get
            {
                return new List<HomepageCustomLinkDTO>
                {
                    new HomepageCustomLinkDTO {Id = 1, Name = "ABC", Url = "https://www.abc.com"},
                    new HomepageCustomLinkDTO {Id = 1, Name = "XYZ", Url = "https://www.xyz.com"}
                };
            }
        }

        /// <summary>
        /// Gets the custom link request.
        /// </summary>
        /// <value>
        /// The custom link request.
        /// </value>
        private static CustomLinkRequest CustomLinkRequest
        {
            get { return new CustomLinkRequest { Id = 1, CompanyId = 1, Department = "IT", FunctionArea = "SE", Name = "Dossier", Url = "https://www.qwe.com", UserId = 114754 }; }
        }

        #endregion

    }
}