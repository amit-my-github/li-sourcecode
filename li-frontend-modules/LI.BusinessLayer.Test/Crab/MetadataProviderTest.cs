using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Globalization;

namespace LI.BusinessLayer.Test.Crab
{
    /// <summary>
    /// Metadata provider test class
    /// </summary>
    [TestClass]
    public class MetadataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IMetadataProvider _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new MetadataProvider("LI")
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
        /// Scenario: Test method GetUrl
        /// Expectation: Result should be valid url
        /// </summary>
        [TestMethod]
        public void GetUrlTest()
        {
            //Arrange
            const string expectedUrl = "http://10.31.17.212:8281/content/viewer/meta/documents/123456";

            //Act
            var po = new PrivateObject(_target);
            var actualUrl = po.Invoke("GetUrl", new object[] { "123456" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedUrl, actualUrl);
        }

        /// <summary>
        /// Scenario: Test method GetUrl with invalid value
        /// Expectation: Result should be empty string
        /// </summary>
        [TestMethod]
        public void GetUrlWithInvalidValueTest()
        {
            //Act
            var po = new PrivateObject(_target);
            var actualUrl = po.Invoke("GetUrl", new object[] { string.Empty }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(string.Empty, actualUrl);
        }

        /// <summary>
        /// Scenario: Test method GetUrl with invalid configuration value
        /// Expectation: Result should be empty string
        /// </summary>
        [TestMethod]
        public void GetUrlWithInvalidConfigurationValueTest()
        {
            //Arrange
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.DocumentMetadataCrabUrl, It.IsAny<string>())).Returns(string.Empty);

            //Act
            var po = new PrivateObject(_target);
            var actualUrl = po.Invoke("GetUrl", new object[] { "123456" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(string.Empty, actualUrl);
        }

        #endregion
    }
}