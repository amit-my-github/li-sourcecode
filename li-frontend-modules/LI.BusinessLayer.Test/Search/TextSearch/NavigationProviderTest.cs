using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Search.TextSearch
{
    /// <summary>
    /// Navigation provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class NavigationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INavigationProvider _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock text searcher
        /// </summary>
        private Mock<ITextSearcher> _mockTextSearcher;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            const string subSiteCode = "LI";
            _mockTextSearcher = new Mock<ITextSearcher>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _target = new NavigationProvider(subSiteCode, _mockTextSearcher.Object, new NavigationParser(subSiteCode, _mockAppUserRepository.Object), _mockAppUserRepository.Object)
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
        /// Scenario: Test method for "GetNavigation" with.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetNavigationWithNullTest()
        {
            //Act
            var actual = _target.GetNavigation(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetNavigation".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetNavigationTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                SearchOption = new SearchOption()
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());

            //Act
            var actual = _target.GetNavigation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
        }

        #endregion
    }
}