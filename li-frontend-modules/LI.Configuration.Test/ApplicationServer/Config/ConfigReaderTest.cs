using LI.Configuration.ApplicationServer;
using LI.Configuration.ApplicationServer.Config;
using LI.Configuration.ApplicationServer.Constants;
using LI.Configuration.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.Configuration.Test.ApplicationServer.Config
{
    /// <summary>
    /// Configuration reader test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ConfigReaderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IConfigReader _target;

        /// <summary>
        /// The mock configuration structure
        /// </summary>
        private Mock<IConfigurationStructure> _mockConfigurationStructure;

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
            _mockConfigurationStructure = new Mock<IConfigurationStructure>();
            _target = new ConfigReader { ConfigStructure = _mockConfigurationStructure.Object };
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
        /// Scenario: Test Read method with string type key.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ReadTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            Dictionary<string, Dictionary<string, Dictionary<string, string>>> configurations = null;
            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            // ReSharper disable once ExpressionIsAlwaysNull
            var actual = _target.Read(configName, configurations);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(2, actual[configName].Count);
            Assert.AreEqual(55, actual[configName]["_DEFAULT_"].Count);
            Assert.AreEqual(1, actual[configName]["TI"].Count);
        }

        /// <summary>
        /// Scenario: Test Read method When Base Folder Not Exist.
        /// Expectation: Method should throw exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void ReadWhenBaseFolderNotExistTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            Dictionary<string, Dictionary<string, Dictionary<string, string>>> configurations = null;
            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(false);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());

            //Act
            // ReSharper disable once ExpressionIsAlwaysNull
            _target.Read(configName, configurations);
        }

        #endregion
    }
}
