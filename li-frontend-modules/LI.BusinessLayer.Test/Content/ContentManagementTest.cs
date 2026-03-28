using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using LI.Model.BusinessModel.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// content management test class         
    /// </summary>
    [TestClass]
    public class ContentManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IContentManagement _target;

        /// <summary>
        /// The mock content repository
        /// </summary>
        private Mock<IContentRepository> _mockContentRepository;

        /// <summary>
        /// The mock log
        /// </summary>
        private Mock<ILogger> _mockLog;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;
        
        /// <summary>
        /// The mock content cache
        /// </summary>
        private Mock<IContentCache> _mockContentCache;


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
            _mockContentRepository = new Mock<IContentRepository>();
            _mockLog = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockContentRepository.SetupAllProperties();
            _mockContentCache = new Mock<IContentCache>();
            _target = new ContentManagement(SubSiteCode.DefaultSubSiteCode, _mockContentRepository.Object, _mockLog.Object, _mockSubSiteInformation.Object, _mockContentCache.Object)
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
        /// Scenario: Test method get content data based on content id
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetContentTest()
        {
            //Arrange
            _mockContentRepository.Setup(x => x.GetContent(It.IsAny<int>())).Returns(ContentManagementTestData.Content);

            //Act
            var actual = _target.GetContent(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id, "Content are not equal");
            Assert.AreEqual("Content1", actual.Name, "ContentName are not equal");
            Assert.AreEqual("Text content1", actual.Content, "Content are not equal");
            Assert.AreEqual("Test", actual.Description, "Content description are not equal");
        }

        /// <summary>
        /// Scenario: Test method get content data for null
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetContentNullTest()
        {
            //Arrange
            _mockContentRepository.Setup(x => x.GetContent(It.IsAny<int>())).Returns(ContentManagementTestData.EmptyContent);

            //Act
            var actual = _target.GetContent(1973);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to delete content data.
        /// Expectation: Result should be Success.
        /// </summary>
        [TestMethod]
        public void DeleteContentTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockContentRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);
            _mockContentCache.Setup(x => x.Expire());

            //Act
            var actualStatus = _target.Delete(1941);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to delete content data.
        /// Expectation: Result should be NotFound.
        /// </summary>
        [TestMethod]
        public void DeleteContentWhenContentNotExistTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;
            _mockContentRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(false);
            
            //Act
            var actualStatus = _target.Delete(1941);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method save content data for web-text
        /// Expectation: Result should be Success.
        /// </summary>
        [TestMethod]
        public void SaveContentTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockContentRepository.Setup(x => x.Save(It.IsAny<Data.Entity.Content>()));
            _mockContentCache.Setup(x => x.Expire());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            //Act
            var actual = _target.Save(TextContent);

            //Assert
            Assert.AreEqual(expectedStatus, actual, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method save content data for web-text
        /// Expectation: Result should be NotFound.
        /// </summary>
        [TestMethod]
        public void SaveContentNullTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;
            _mockContentRepository.Setup(x => x.Save(null));
            _mockContentCache.Setup(x => x.Expire());

            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method save content data for web-text
        /// Expectation: Result should be Duplicate.
        /// </summary>
        [TestMethod]
        public void SaveAlreadyExistsContentTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Duplicate; 
            _mockContentRepository.Setup(x => x.Save(It.IsAny<Data.Entity.Content>()));
            _mockContentCache.Setup(x => x.Expire());
            _mockContentRepository.Setup(x => x.IsContentExist(It.IsAny<Data.Entity.Content>())).Returns(true).Verifiable();

            //Act
            var actual = _target.Save(TextContent);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }
        
        #endregion

        #region TestData

        /// <summary>
        /// Gets the content of the text.
        /// </summary>
        /// <value>
        /// The content of the text.
        /// </value>
        private static TextContent TextContent
        {
            get
            {
                return new TextContent
                {
                    SubSiteId = 1,
                    Content = "Test Description",
                    Name = "Test"
                };
            }
        }
        
        #endregion
    }
}
