using LI.BusinessLayer.Document;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Fallback setting management test class
    /// </summary>
    [TestClass]
    public class FallbackSettingManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private FallbackSettingManagement _target;

        /// <summary>
        /// The mock document fallback repository
        /// </summary>
        private Mock<IDocumentFallbackRepository> _mockDocumentFallbackRepository;

        /// <summary>
        /// The mock fallback cache
        /// </summary>
        private Mock<IFallbackCache> _mockFallbackCache;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<BusinessLayer.Logging.ILogger> _mockLogger;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDocumentFallbackRepository = new Mock<IDocumentFallbackRepository>();
            _mockDocumentFallbackRepository.SetupAllProperties();
            _mockFallbackCache = new Mock<IFallbackCache>();
            _mockLogger = new Mock<BusinessLayer.Logging.ILogger>();
            _mockFallbackCache.SetupAllProperties();
            _target = new FallbackSettingManagement(SubSiteCode.LegalIntelligence, _mockDocumentFallbackRepository.Object, _mockFallbackCache.Object, _mockLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: test fallback delete successfully for selected fallback.
        /// Expectation: Return success as status and data will be deleted from database.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _mockDocumentFallbackRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockDocumentFallbackRepository.Setup(x => x.GetDocumentFallbackById(It.IsAny<long>())).Returns(FallbackDetail);

            //Act
            var actual = _target.Delete(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDocumentFallbackRepository.Verify();
        }

        /// <summary>
        /// Scenario: test fallback delete successfully for invalid fallback id.
        /// Expectation: Return data not found as status.
        /// </summary>
        [TestMethod]
        public void DeleteWithInvalidFallbackIdTest()
        {
            //Arrange
            _mockDocumentFallbackRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.Delete(0, 0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: User clicks on save button in default view.
        /// Expectation:response status should be success and save document fallback in db.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange

            _mockDocumentFallbackRepository.Setup(x => x.Add(It.IsAny<DocumentFallback>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockDocumentFallbackRepository.Setup(x => x.GetDocumentFallbackById(It.IsAny<long>())).Returns(FallbackDetail);
            _mockDocumentFallbackRepository.Setup(x => x.IsFallbackExist(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.Save(FallbackSettingsData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDocumentFallbackRepository.Verify();
        }

        /// <summary>
        /// Scenario: User clicks on save button in fallback default view by entering existed fallback in db.
        /// Expectation:response status should be already exists.
        /// </summary>
        [TestMethod]
        public void SaveWhenFallbackAlreadyExistsTest()
        {
            //Arrange
            _mockDocumentFallbackRepository.Setup(x => x.Add(It.IsAny<DocumentFallback>())).Verifiable();
            _mockDocumentFallbackRepository.Setup(x => x.IsFallbackExist(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Save(FallbackSettingsData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual);
        }

        /// <summary>
        ///  Scenario: Test method for null request. 
        /// Expectation: The delete function will call and return the not found response.
        /// </summary>
        [TestMethod]
        public void SaveNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the fallback settings data.
        /// </summary>
        /// <value>
        /// The fallback settings data.
        /// </value>
        public static FallbackSetting FallbackSettingsData => new FallbackSetting
        {
            Id = 1,
            Publisher = "Diversen",
            Source = "Blog - BirdBuzz",
            PresentationType = PresentationType.LocalContentPresentation
        };

        /// <summary>
        /// Gets the document fallback.
        /// </summary>
        /// <value>
        /// The document fallback .
        /// </value>
        private static DocumentFallback FallbackDetail => new DocumentFallback { Id = 1, Source = "Dirkzwager Arbeidsrecht", Publisher = "Diversen" };

        #endregion
    }
}
