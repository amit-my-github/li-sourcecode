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
    /// News list provider test class         
    /// </summary>
    [TestClass]
    public class NewsListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INewsListProvider _target;

        /// <summary>
        /// The mock news repository
        /// </summary>
        private Mock<INewsRepository> _mockNewsRepository;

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
            _mockNewsRepository = new Mock<INewsRepository>();
            _mockNewsRepository.SetupAllProperties();
            _target = new NewsListProvider("LI", _mockNewsRepository.Object)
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
        /// Scenario: Test method get company news
        /// Expectation: Result should not null and contains list of company news data.
        /// </summary>
        [TestMethod]
        public void GetCompanyNewsTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetCompanyNews(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(NewsListTestData.CompanyNews);
            _mockNewsRepository.Setup(x => x.GetTotalCompanyNews(It.IsAny<int>())).Returns(5);

            //Act
            var actual = _target.GetNews(ListRequestCompanyData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.News[0].Id, "Id is not equal");
            Assert.AreEqual("Test", actual.News[0].Header, "Header is not equal");
            Assert.AreEqual("Harshad", actual.News[0].CreatedBy, "Createdby is not equal");
            Assert.AreEqual(5, actual.TotalResult, "Total result is not equal");
            Assert.AreEqual(true, actual.News[0].IsExpired);
            Assert.AreEqual(true, actual.News[1].IsExpired);
            Assert.AreEqual(true, actual.News[2].IsExpired);
        }


        /// <summary>
        /// Scenario: Test method get company news list paging criteria for null
        /// Expectation: Result should be null and contains list of newsdata.
        /// </summary>
        [TestMethod]
        public void GetCompanyNewsNullTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetNews(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(NewsListTestData.EmptyNews);

            //Act
            var actual = _target.GetNews(ListRequestCompanyData);

            //Assert
            Assert.AreEqual(0, actual.News.Count, "Total result is not 0");
        }


        /// <summary>
        /// Scenario: Test method get news list for li-admin
        /// Expectation: Result should not null and contains list of newsdata.
        /// </summary>
        [TestMethod]
        public void GetNewsTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetNews(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(NewsListTestData.News);
            _mockNewsRepository.Setup(x => x.GetTotalNews(It.IsAny<int>())).Returns(5);

            //Act
            var actual = _target.GetNews(ListRequestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual.News[0].Id, "Id is not equal");
            Assert.AreEqual("Test", actual.News[0].Header, "Header is not equal");
            Assert.AreEqual(5, actual.TotalResult, "Total result is not equal");
            Assert.AreEqual(true, actual.News[0].IsExpired);
            Assert.AreEqual(false, actual.News[1].IsExpired);
        }


        /// <summary>
        /// Scenario: Test method get li-admin news list paging criteria for null
        /// Expectation: Result should be null and contains list of newsdata.
        /// </summary>
        [TestMethod]
        public void GetNewsNullTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetNews(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(NewsListTestData.EmptyNews);

            //Act
            var actual = _target.GetNews(ListRequestData);

            //Assert
            Assert.AreEqual(0, actual.News.Count, "Total result is not 0");
        }

        /// <summary>
        /// Scenario: Test method get company news for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyNewsNullRequestTest()
        {
            //Act
            var actual = _target.GetNews(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the list request company data.
        /// </summary>
        /// <value>
        /// The list request company data.
        /// </value>
        private static NewsListRequest ListRequestCompanyData
        {
            get
            {
                return new NewsListRequest
                {
                    CompanyId = 526,
                    IsCompanyMode = true,
                    StartOffset = 1,
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the list request data.
        /// </summary>
        /// <value>
        /// The list request data.
        /// </value>
        private static NewsListRequest ListRequestData
        {
            get
            {
                return new NewsListRequest
                {
                    IsCompanyMode = false,
                    StartOffset = 1,
                    SubSiteId = 1
                };
            }
        }

        #endregion
    }
}
