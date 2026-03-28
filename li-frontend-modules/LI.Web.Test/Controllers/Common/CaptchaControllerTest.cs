using LI.Web.Controllers.Common;
using LI.Web.Core.General.WebConstants;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Test class for CaptchaController
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
    [TestClass]
    public class CaptchaControllerTest : TestBase
    {
        #region Member variables
        
        /// <summary>
        /// The target controller
        /// </summary>
        private CaptchaController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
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
            _target = new CaptchaController();
            InitializeController(_target);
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

        #region Test methods

        /// <summary>
        /// Scenario: Test GetCaptcha action. 
        /// Expectation: captcha should be created
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha"), TestMethod]
        public void GetCaptchaTest()
        {
            //Act
            var pageName = CaptchaCodeSupportPageNames.ForgotPassword;
            var captchaImage = _target.GetCaptcha(pageName) as FileContentResult;

            //Assert
            var captchaImageText = _target.TempData[GeneralTempDataKeyName.ForgotPasswordCaptchaCode].ToString();
            Assert.IsNotNull(captchaImage, "GetCaptcha return null object");
            Assert.AreEqual("image/jpeg", captchaImage.ContentType, "Incorrect content type");
            Assert.IsTrue(captchaImageText.Length > 0, "CaptchaImageText is empty");
            Assert.IsTrue(captchaImageText.Length == 5, "Incorrect CaptchaImageText and CaptchaImage");
        }

        /// <summary>
        /// Scenario: Test GetCaptcha action. 
        /// Expectation: captcha should not be created
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha"), TestMethod]
        public void GetCaptchaNullTest()
        {
            //Act
            var captchaImage = _target.GetCaptcha(null) as FileContentResult;

            //Assert
            Assert.IsNull(captchaImage, "GetCaptcha return not null object");
        }

        /// <summary>
        /// Scenario: Test GetCaptcha action for tempdata already exist. 
        /// Expectation: Temp data already should remove first and then captcha should be created
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha"), TestMethod]
        public void GetCaptchaWithExistingTempDataTest()
        {
            //Arrange
            _target.TempData[GeneralTempDataKeyName.RegistrationCaptchaCode] = "5Q7C4T78";

            //Act
            var pageName = CaptchaCodeSupportPageNames.Registration;
            var captchaImage = _target.GetCaptcha(pageName) as FileContentResult;

            //Assert
            var captchaImageText = _target.TempData[GeneralTempDataKeyName.RegistrationCaptchaCode].ToString();
            Assert.IsNotNull(captchaImage, "GetCaptcha return null object");
            Assert.AreEqual("image/jpeg", captchaImage.ContentType, "Incorrect content type");
            Assert.AreNotEqual("5Q7C4T78", captchaImageText, "TempData not clear");
            Assert.IsTrue(captchaImageText.Length > 0, "CaptchaImageText is empty");
            Assert.IsTrue(captchaImageText.Length == 5, "Incorrect CaptchaImageText and CaptchaImage");
        }

        /// <summary>
        /// Scenario: Test Refresh Captcha action 
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha"), TestMethod]
        public void RefreshCaptchaTest()
        {
            //Act
            var pageName = CaptchaCodeSupportPageNames.ForgotPassword;
            var actual = _target.RefreshCaptcha(pageName) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
        }


        #endregion
    }
}
