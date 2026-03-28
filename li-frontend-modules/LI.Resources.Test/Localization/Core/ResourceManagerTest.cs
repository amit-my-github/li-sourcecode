using LI.Resources.Localization;
using LI.Resources.Localization.Core;
using LI.Resources.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.Resources.Test.Localization.Core
{
    /// <summary>
    /// Resource manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ResourceManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IResourceManager _target;

        private Mock<IResourceReader> _mockResourceReader;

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
            _mockResourceReader = new Mock<IResourceReader>();
            _target = new ResourceManager(_mockResourceReader.Object);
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
        /// Scenario: Test "GetResource" method
        /// Expectation: Result should be "My en-US"
        ///</summary>
        [TestMethod]
        public void GetResourceTest()
        {
            //Arrange
            const string key = "CompanyName";
            var cultureInfo = CultureInfo.CreateSpecificCulture("en-US");
            const string expected = "My en-US";
            _target.Clear();
            _target.FileNameSuffix = "TextResources";
            _mockResourceReader.Setup(x => x.Read(It.IsRegex("TextResources\\.en-US\\.resx"))).Returns(new Dictionary<string, string> {{ "CompanyName", "My en-US" } });
            _mockResourceReader.Setup(x => x.Read(It.IsRegex("TextResources\\.resx"))).Returns(new Dictionary<string, string> { { "CompanyName", "My Default" } });

            //Act
            var actual = _target.GetResource(key, cultureInfo);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetResource" method when file does not exist
        /// Expectation: Result should be "My Default"
        ///</summary>
        [TestMethod]
        public void GetResourceWhenFileDoesNotExistTest()
        {
            //Arrange
            const string key = "CompanyName";
            var cultureInfo = CultureInfo.CreateSpecificCulture("en-US");
            const string expected = "My Default";
            _target.Clear();
            _target.FileNameSuffix = "TextResources";
            _mockResourceReader.Setup(x => x.Read(It.IsRegex("TextResources\\.en-US\\.resx"))).Returns(new Dictionary<string, string>());
            _mockResourceReader.Setup(x => x.Read(It.IsRegex("TextResources\\.resx"))).Returns(new Dictionary<string, string> { { "CompanyName", "My Default" } });

            //Act
            var actual = _target.GetResource(key, cultureInfo);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetResource" method when key does not exist
        /// Expectation: Result should be "CompanyName"
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ResourceNotFoundException))]
        public void GetResourceWhenKeyDoesNotExistTest()
        {
            //Arrange
            const string key = "CompanyName";
            var cultureInfo = CultureInfo.CreateSpecificCulture("en-US");
            _target.Clear();
            _target.FileNameSuffix = "TextResources";
            _mockResourceReader.Setup(x => x.Read(It.IsRegex("TextResources\\.en-US\\.resx"))).Returns(new Dictionary<string, string> { { "Name", "My en-US" } });
            _mockResourceReader.Setup(x => x.Read(It.IsRegex("TextResources\\.resx"))).Returns(new Dictionary<string, string> { { "Name", "My Default" } });

            //Act
            _target.GetResource(key, cultureInfo);
        }

        /// <summary>
        /// Scenario: Test "GetResource" method when Culture is null
        /// Expectation: Result should be "My nl-NL"
        ///</summary>
        [TestMethod]
        public void GetResourceWhenCultureIsNullTest()
        {
            //Arrange
            const string key = "CompanyName";
            const string expected = "My nl-NL";
            _target.Clear();
            _target.FileNameSuffix = "TextResources";
            _mockResourceReader.Setup(x => x.Read(It.IsRegex("TextResources\\.nl-NL\\.resx"))).Returns(new Dictionary<string, string> { { "CompanyName", "My nl-NL" } });
            _mockResourceReader.Setup(x => x.Read(It.IsRegex("TextResources\\.resx"))).Returns(new Dictionary<string, string> { { "CompanyName", "My Default" } });

            //Act
            var actual = _target.GetResource(key, null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
