using LI.BusinessLayer.Content;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Content;
using LI.Model.BusinessModel.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// content list provider test class         
    /// </summary>
    [TestClass]
    public class ContentListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IContentListProvider _target;

        /// <summary>
        /// The mock content repository
        /// </summary>
        private Mock<IContentRepository> _mockContentRepository;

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
            _mockContentRepository.SetupAllProperties();
            _target = new ContentListProvider("LI", _mockContentRepository.Object)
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
        /// Scenario: Test method get content list for web-text
        /// Expectation: Result should not null and contains list of content data.
        /// </summary>
        [TestMethod]
        public void GetContentsTest()
        {
            //Arrange
            const string expectedCultureCode = CultureCode.EnglishUnitedStates;
            _mockContentRepository.Setup(x => x.GetContents(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(ContentListTestData.Contents);

            //Act
            var actual = _target.GetContents(ListRequestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TextContents[0].Id, "Content are not equal");
            Assert.AreEqual("Content1", actual.TextContents[0].Name, "ContentName are not equal");
            Assert.AreEqual("Text content1", actual.TextContents[0].Content, "Content are not equal");
            Assert.AreEqual("Test", actual.TextContents[0].Description, "Content description are not equal");
            Assert.AreEqual(expectedCultureCode, actual.TextContents[0].CultureCode, "Content Culture Code are not equal");
        }


        /// <summary>
        /// Scenario: Test method get content list paging criteria for null
        /// Expectation: Result should be null and contains list of content data.
        /// </summary>
        [TestMethod]
        public void GetContentListNullTest()
        {
            //Arrange
            _mockContentRepository.Setup(x => x.GetContents(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(ContentListTestData.EmptyContents);

            //Act
            var actual = _target.GetContents(ListRequestData);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetContentListForNullRequestTest()
        {
            //Act
            var actual = _target.GetContents(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the list request data.
        /// </summary>
        /// <value>
        /// The list request data.
        /// </value>
        private static TextContentListRequest ListRequestData
        {
            get
            {
                return new TextContentListRequest
                {
                    StartOffset = 1,
                    SubSiteId = 1,
                    CultureCode = CultureCode.EnglishUnitedStates
                };
            }
        }

        #endregion
    }
}
