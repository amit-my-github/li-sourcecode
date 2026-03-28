using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Content Provider Test Class.
    /// </summary>
    [TestClass]
    public class ContentProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompany;

        /// <summary>
        /// The mock content cache
        /// </summary>
        private Mock<IContentCache> _mockContentCache;

        /// <summary>
        /// The mock site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSiteInformation;

        /// <summary>
        /// The target
        /// </summary>
        private IContentProvider _target;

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
        /// Mies the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockContentCache = new Mock<IContentCache>();
            _mockCompany = new Mock<ICompanyRepository>();
            _mockSiteInformation = new Mock<ISubSiteInformation>();
            _target = new ContentProvider(SubSiteCode.LegalIntelligence, _mockContentCache.Object, _mockSiteInformation.Object, _mockCompany.Object)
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
        /// Scenario: Gets the web content with null keys test.
        /// Expectation: It should return all content.
        /// </summary>
        [TestMethod]
        public void GetWebContentByKeysNullKeysTest()
        {
            //Arrange
            var expectedWebContentCount = 0;

            //Act
            var actual = _target.GetWebContentByKeys(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedWebContentCount, actual.Count);
        }

        /// <summary>
        /// Scenario: Gets the web content by keys test.
        /// Expectation: It will return appropriate contents as passed in arguments.
        /// </summary>
        [TestMethod]
        public void GetWebContentByKeysTest()
        {
            //Arrange
            List<string> key = new List<string>();
            _mockSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockContentCache.Setup(x => x.GetContentByName(It.IsAny<string>(), It.IsAny<int?>())).Returns("Jurisdich Disclaimer");
            key.Add("Info_Jurisdich_Disclaimer");

            //Act
            var actual = _target.GetWebContentByKeys(key);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("Jurisdich Disclaimer", actual["Info_Jurisdich_Disclaimer"]);
        }

        /// <summary>
        /// Scenario: Gets the web content by keys test when key missing.
        /// Expectation: It will return appropriate contents as passed in arguments.
        /// </summary>
        [TestMethod]
        public void GetWebContentByKeysWhenKeyMissingTest()
        {
            //Arrange
            List<string> key = new List<string>();
            _mockSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockContentCache.Setup(x => x.GetContentByName(It.IsAny<string>(), It.IsAny<int?>())).Returns((string)null);
            key.Add("Info_Jurisdich_Disclaimer");

            //Act
            var actual = _target.GetWebContentByKeys(key);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(null, actual["Info_Jurisdich_Disclaimer"]);
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <returns>Returns the site Id.</returns>
        private static SiteInformationDTO GetSiteInformation()
        {
            return new SiteInformationDTO
            {
                ID = 1
            };
        }

        /// <summary>
        /// Scenario: Gets the web content by key null key test.
        /// Expectation: Returns null as value ,because key value is null.
        /// </summary>
        [TestMethod]
        public void GetWebContentByKeyNullKeyTest()
        {
            //Act
            var actual = _target.GetWebContentByKey(null);

            //Assert
            Assert.IsNull(actual);
            Assert.AreEqual(null, (string)null);
        }

        /// <summary>
        /// Scenario: Gets the web content by empty key test.
        /// Expectation: Returns null as value ,because key value is null.
        /// </summary>
        [TestMethod]
        public void GetWebContentByKeyEmptyKeyTest()
        {
            //Arrange
            var key = string.Empty;

            //Act
            var actual = _target.GetWebContentByKey(key);

            //Assert
            Assert.IsNull(actual);
            Assert.AreEqual(null, (string)null);

        }

        /// <summary>
        /// Scenario: Gets the web content by key test.
        /// Expectation: Returns the appropriate content.
        /// </summary>
        [TestMethod]
        public void GetWebContentByKeyTest()
        {
            //Arrange          
            _mockSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockContentCache.Setup(x => x.GetContentByName(It.IsAny<string>(), It.IsAny<int?>())).Returns("Info_Jurisdich_Disclaimer");

            //Act
            var actual = _target.GetWebContentByKey("Info_Jurisdich_Disclaimer");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Info_Jurisdich_Disclaimer", actual);
        }

        /// <summary>
        /// Scenario: Gets the web content by key test when key missing.
        /// Expectation: Returns the appropriate content.
        /// </summary>
        [TestMethod]
        public void GetWebContentByKeyWhenKeyMissingTest()
        {
            //Arrange          
            _mockSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockContentCache.Setup(x => x.GetContentByName(It.IsAny<string>(), It.IsAny<int?>())).Returns((string)null);

            //Act
            var actual = _target.GetWebContentByKey("Info_Jurisdich_Disclaimer");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Gets the reset password page content test.
        /// Expectation: Returns the reset password page contents.
        /// </summary>
        [TestMethod]
        public void GetResetPasswordPageContentTest()
        {
            //Arrange
            _mockSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockContentCache.Setup(x => x.GetContentByName(It.IsAny<string>(), It.IsAny<int?>())).Returns("this is tested halloo");

            //Act
            var actual = _target.GetResetPasswordPageContent();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("this is tested halloo", actual[ContentKey.ChangePasswordTextTop]);
        }

        /// <summary>
        /// Scenario: Gets the feedback content with null site code test.
        /// Expectation: Returns the null value.
        /// </summary>
        [TestMethod]
        public void GetFeedbackContentNullSiteCodeTest()
        {
            //Arrange
            var companyId = 746;

            //Act
            var actual = _target.GetFeedbackContent(null, companyId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Gets the feedback content if helpdesk is not enabled.
        /// Expected: Returns the regular feedback content text.
        /// </summary>
        [TestMethod]
        public void GetFeedbackContentHelpdeskNotEnabled()
        {
            //Arrange
            var companyId = 746;
            var sitecode = "LI";
            _mockSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(GetSiteInformation());
            _mockContentCache.Setup(x => x.GetContentByName(It.IsAny<string>(), It.IsAny<int?>())).Returns("Do you have comments or suggestions about Legal Intelligence, or do you want to ask a question? Fill in the form below, or contact us via info@legalintelligence.com or 078 644 99 44");

            //Act
            var actual = _target.GetFeedbackContent(sitecode,companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Do you have comments or suggestions about Legal Intelligence, or do you want to ask a question? Fill in the form below, or contact us via info@legalintelligence.com or 078 644 99 44", actual);
        }

        /// <summary>
        /// Scenario :Gets the specific feedback content set by user when helpdesk feature is enabled.
        /// Expectation :Returns the feedback content text set by admin.
        /// </summary>
        [TestMethod]
        public void GetFeedbackContentEnableHelpdesk()
        {
            //Arrange
            var sitecode = "LI";
            var companyId = 746;
            _mockCompany.Setup(x => x.GetCompanySettings(It.IsAny<int>())).Returns(GetCompanyInformation());

            //Act
            var actual = _target.GetFeedbackContent(sitecode, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Hello !! this is demo enable help desk content", actual);
        }

        /// <summary>
        /// Gets the company information.
        /// </summary>
        /// <returns>Returns the Helpdesk enable and other parameters for feedback content.</returns>
        private static CompanyDTO GetCompanyInformation()
        {
            return new CompanyDTO
            {
                CompID = 746,
                IsHelpdesk = true,
                FeedbackText = "Hello !! this is demo enable help desk content",
            };
        }
    }

    #endregion
}