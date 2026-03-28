using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace LI.BusinessLayer.Test.Search.Configuration
{
    /// <summary>
    /// Placeholder provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PlaceholderProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPlaceholderProvider _target;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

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
            _mockFileWrapper = new Mock<IFileWrapper>();
            _target = new PlaceholderProvider(_mockFileWrapper.Object)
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
        /// Scenario: Test method for "GetPlaceholder".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPlaceholderTest()
        {
            //Arrange
            var file = new List<string>
            {
                "d:\\Placeholder.xml"
            };
            _mockFileWrapper.Setup(x => x.ReadXml(It.IsAny<string>())).Returns(TestResourceHelper.GetData("Placeholder.xml"));

            //Act
            var actual = _target.GetPlaceholder(file);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("https://solr.test.legalintelligence.com/solr/Legal", actual["solr.cloud.search.core.url"]);
            Assert.AreEqual("AwarenessBox", actual["solr.cloud.awarenessBox.collection.name"]);
        }

        /// <summary>
        /// Scenario: Test method for "GetPlaceholder" when no document.
        /// Expectation: Result should be zero. 
        ///</summary>
        [TestMethod]
        public void GetPlaceholderWhenNoDocumentTest()
        {
            //Arrange
            var file = new List<string>
            {
                "d:\\Placeholder.xml"
            };
            _mockFileWrapper.Setup(x => x.ReadXml(It.IsAny<string>())).Returns((XDocument)null);

            //Act
            var actual = _target.GetPlaceholder(file);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetPlaceholder" when no placeholder.
        /// Expectation: Result should be zero. 
        ///</summary>
        [TestMethod]
        public void GetPlaceholderWhenNoPlaceholderTest()
        {
            //Arrange
            var file = new List<string>
            {
                "d:\\Placeholder.xml"
            };
            const string text = "<?xml version=\"1.0\" encoding=\"utf - 8\"?><placeholders></placeholders>";
            _mockFileWrapper.Setup(x => x.ReadXml(It.IsAny<string>())).Returns(XDocument.Parse(text));

            //Act
            var actual = _target.GetPlaceholder(file);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        #endregion
    }
}