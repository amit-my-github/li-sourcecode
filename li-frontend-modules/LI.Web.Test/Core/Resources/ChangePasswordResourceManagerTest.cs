using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;

namespace LI.Web.Test.Core.Resources
{
    /// <summary>
    /// forgot password resource manager test
    /// </summary>
    [TestClass]
    public class ChangePasswordResourceManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The _target
        /// </summary>
        private ChangePasswordResourceManager _target;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
            _target = new ChangePasswordResourceManager("LI")
            {
                WebContentService = MockWebContentServiceProxy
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
        /// Changes the password top text.
        /// </summary>
        [TestMethod]
        public void ChangePasswordTopTextTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetResetPasswordPageContent())
                                     .Return(TestData.ChangePasswordTopText).IgnoreArguments();
            // Act
            var changePasswordTopText = _target.ChangePasswordTopText;
            // Assert
            Assert.AreEqual("ChangePasswordContainsTextTop", changePasswordTopText, "Change password top text not set properly");
        }

        /// <summary>
        /// Changes the password term and condition text test.
        /// </summary>
        [TestMethod]
        public void ChangePasswordTermAndConditionTextTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetResetPasswordPageContent())
                                     .Return(TestData.ChangePasswordTermAndConditionText).IgnoreArguments();
            // Act
            var changePasswordTermAndConditionText = _target.ChangePasswordTermAndConditionText;
            // Assert
            Assert.AreEqual("ChangePasswordTermsConditionsText", changePasswordTermAndConditionText, "Change password terms conditions text not set properly");
        }

        /// <summary>
        /// Welcomes the text test.
        /// </summary>
        [TestMethod]
        public void WelcomeTextTest()
        {
            // Arrange
            SessionManager.UserEmailAddress = TestUserData.Email;
            // Act
            var welcomeText = _target.WelcomeText;
            
            // Assert
            Assert.AreEqual("welkom bij Legal Intelligence.", welcomeText, "welcomeText are not set properly");
        }

        #endregion
    }
}
