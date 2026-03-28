using LI.Web.Controllers.PublicPage;
using LI.Web.Core.General;
using LI.Web.Core.HtmlHelpers;
using LI.Web.Core.Resources;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Core.HtmlHelpers
{
    /// <summary>
    /// HtmlControlHelper Test Class.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class HtmlControlHelperTest : TestBase
    {
        #region Member variables

        private HomeController _target;
        private HtmlHelper<LogOnViewModel> _htmlHelper;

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
            _target = new HomeController();
            InitializeController(_target);

            var logOn = new LogOnViewModel { UserName = string.Empty, Password = string.Empty };
            _htmlHelper = CreateHtmlHelperForModel(logOn);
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
        /// Customs the text box for test.
        /// </summary>
        [TestMethod]
        public void CustomTextBoxForTest()
        {
            var mvcHtmlString = _htmlHelper.CustomTextBoxFor(l => l.UserName, null);
            //Assert
            Assert.AreEqual("<input id=\"UserName\" maxlength=\"100\" name=\"UserName\" type=\"text\" value=\"\" />", mvcHtmlString.ToString(), "MvcHtmlString is not as expected.");
        }

        /// <summary>
        /// Customs the text box for with null expression test.
        /// </summary>
        [TestMethod]
        public void CustomTextBoxForWithoutMaximumLengthTest()
        {
            var mvcHtmlString = _htmlHelper.CustomTextBoxFor(l => l.RememberMe, null);
            //Assert
            Assert.AreEqual("<input id=\"RememberMe\" name=\"RememberMe\" type=\"text\" value=\"\" />", mvcHtmlString.ToString(), "MvcHtmlString is not as expected.");
        }

        /// <summary>
        /// Customs the text area for test.
        /// </summary>
        [TestMethod]
        public void CustomTextAreaForTest()
        {
            var mvcHtmlString = _htmlHelper.CustomTextAreaFor(l => l.UserName, null);
            //Assert
            Assert.AreEqual(mvcHtmlString.ToString(), "<textarea cols=\"20\" id=\"UserName\" maxlength=\"100\" name=\"UserName\" rows=\"2\">" + Environment.NewLine + "</textarea>", "MvcHtmlString is not as expected");
        }

        /// <summary>
        /// Customs the text area for for with null expression test.
        /// </summary>
        [TestMethod]
        public void CustomTextAreaForWithoutMaximumLengthTest()
        {
            var mvcHtmlString = _htmlHelper.CustomTextAreaFor(l => l.RememberMe, null);
            //Assert
            Assert.AreEqual(mvcHtmlString.ToString(),
                            "<textarea cols=\"20\" id=\"RememberMe\" name=\"RememberMe\" rows=\"2\">" +
                            Environment.NewLine + "</textarea>", "MvcHtmlString is not as expected.");
        }

        /// <summary>
        /// Custom Password For Test
        /// </summary>
        [TestMethod]
        public void CustomPasswordForTest()
        {
            var mvcHtmlString = _htmlHelper.CustomPasswordFor(l => l.Password, null);
            //Assert
            Assert.AreEqual("<input id=\"Password\" maxlength=\"50\" name=\"Password\" type=\"password\" />", mvcHtmlString.ToString(), "MvcHtmlString is not as expected");
        }

        /// <summary>
        /// Custom Password For Test
        /// </summary>
        [TestMethod]
        public void CustomPasswordForWithoutMaximumLengthTest()
        {
            var mvcHtmlString = _htmlHelper.CustomPasswordFor(l => l.RememberMe, null);
            //Assert
            Assert.AreEqual("<input id=\"RememberMe\" name=\"RememberMe\" type=\"password\" />", mvcHtmlString.ToString(), "MvcHtmlString is not as expected.");
        }

        /// <summary>
        /// Set FocusToTest with expression
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Lemda"), TestMethod]
        public void SetFocusToLemdaExpressionTest()
        {
            var mvcHtmlString = _htmlHelper.SetFocusTo(l => l.UserName);
            //Assert
            Assert.AreEqual("<script type='text/javascript'>$(function() {$('#UserName').focus();});</script>", mvcHtmlString.ToString(), "MvcHtmlString is not as expected.");
        }

        /// <summary>
        ///  Set FocusToTest With String Value
        /// </summary>
        [TestMethod]
        public void SetFocusStringTest()
        {
            var mvcHtmlString = _htmlHelper.SetFocusTo("UserName");
            //Assert
            Assert.AreEqual("<script type='text/javascript'>$(function() {$('#UserName').focus();});</script>", mvcHtmlString.ToString(), "MvcHtmlString is not as expected.");
        }

        /// <summary>
        /// Lights the box link test.
        /// </summary>
        [TestMethod]
        public void LightBoxLinkTest()
        {
            var request = new LightBoxLinkRequest
            {
                LightBoxId = "divUserPassword",
                LinkText = "Change Password",
                LightBoxUrl = "~/FrontEnd/UserProfile/UserPassword",
                LightBoxWidth = 400,
                ParentId = "",
                ModelData = null,
                HtmlAttributes = null,
                AllowHtml = false,
            };
            var mvcHtmlString = _htmlHelper.LightBoxLink(request);
            var htmlString = HttpUtility.HtmlDecode(mvcHtmlString.ToString());
            Assert.AreEqual("<a data-parentid=\"\" data-url=\"~/FrontEnd/UserProfile/UserPassword\" href=\"javascript:openLightBox('divUserPassword',400,'~/FrontEnd/UserProfile/UserPassword','','');\">Change Password</a>", htmlString,
                            "MvcHtmlString is not as expected.");
        }

        /// <summary>
        /// Lights the box link with HTML attributes test.
        /// </summary>
        [TestMethod]
        public void LightBoxLinkWithHtmlAttributesTest()
        {
            var request = new LightBoxLinkRequest
            {
                LightBoxId = "divUserPassword",
                LinkText = "Change Password",
                LightBoxUrl = "~/FrontEnd/UserProfile/UserPassword",
                LightBoxWidth = 400,
                ParentId = "",
                ModelData = null,
                HtmlAttributes = new { @class = "lighboxlink" },
                AllowHtml = false,
            };
            var mvcHtmlString = _htmlHelper.LightBoxLink(request);
            var htmlString = HttpUtility.HtmlDecode(mvcHtmlString.ToString());
            Assert.AreEqual("<a class=\"lighboxlink\" data-parentid=\"\" data-url=\"~/FrontEnd/UserProfile/UserPassword\" href=\"javascript:openLightBox('divUserPassword',400,'~/FrontEnd/UserProfile/UserPassword','','');\">Change Password</a>", htmlString,
                            "MvcHtmlString is not as expected.");
        }

        /// <summary>
        /// Scenario: Test method for Generate menu action link.
        /// Expectation: Test method should return link with new design feature flag.
        /// </summary>
        [TestMethod]
        public void CustomActionLinkTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            const string expectedLink = "<a href=\"/dossiers\" id=\"menu-dossier\"><span class='ic-folder'></span>Dossiers</a>";

            //Act
            var mvcHtmlString = _htmlHelper.MenuActionLink(TextResources.Dossiers, "Index", "dossiers", null, new { @class = "ic-folder", @id = "menu-dossier" });
            var htmlString = HttpUtility.HtmlDecode(mvcHtmlString.ToString());

            //Assert
            Assert.IsNotNull(htmlString, "Result should not be null");
            Assert.AreEqual(expectedLink, htmlString);
        }

        #endregion
    }
}


