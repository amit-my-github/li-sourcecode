using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// Website tour count test class.
    /// </summary>
    [TestClass]
    public class TourCountTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ITourCount _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _target = new TourCount
            {
                WebsiteTourServiceProxy = MockWebsiteTourServiceProxy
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
        /// Scenario: Test "GetCount" method.
        /// Expectation: Session will have count.
        /// </summary>
        [TestMethod]
        public void GetCountTest()
        {
            //Arrange
            const int userId = 1;
            SessionManager.UnvisitedToursCount = 1;
            MockWebsiteTourServiceProxy.Expect(x => x.GetUnvisitedToursCount(userId)).Return(1);

            //Act
            _target.GetCount(userId);

            //Assert
            Assert.IsTrue(SessionManager.UnvisitedToursCount.HasValue);
            Assert.AreEqual(1, SessionManager.UnvisitedToursCount.Value);
        }

        /// <summary>
        /// Scenario: Test "GetCount" method when session is null.
        /// Expectation: Session will have count.
        /// </summary>
        [TestMethod]
        public void GetCountWhenSessionAlreadyFilledTest()
        {
            //Arrange
            const int userId = 1;
            SessionManager.UnvisitedToursCount = null;
            MockWebsiteTourServiceProxy.Expect(x => x.GetUnvisitedToursCount(userId)).Return(1);

            //Act
            _target.GetCount(userId);

            //Assert
            Assert.IsTrue(SessionManager.UnvisitedToursCount.HasValue);
            Assert.AreEqual(1, SessionManager.UnvisitedToursCount.Value);
        }

        #endregion
    }
}
