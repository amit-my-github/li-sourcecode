using LI.Configuration.ApplicationServer;
using LI.Configuration.ApplicationServer.Config;
using LI.Configuration.ApplicationServer.Constants;
using LI.Configuration.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.Configuration.Test.ApplicationServer.Config
{
    /// <summary>
    /// ConfigurationManagerTest test class
    /// </summary>
    [TestClass]
    public class ConfigurationManagerTest : TestBase
    {
        #region Member variables
                
        /// <summary>
        /// The target
        /// </summary>
        private IConfigManager _target;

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
            _target = new ConfigManager {Reader = new ConfigReader {ConfigStructure = _mockConfigurationStructure.Object}};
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
        /// Scenario: Test GetKeyInternal method with string type key.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalTest()
         {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "WebsiteBaseURL";
            const string siteCode = "LI";
            const string expected = "http://localhost/LI_Web";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal<string>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method Without Value Parameter.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalWithoutValueParameterTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "Test1";
            const string siteCode = "LI";
            const string expected = "<test>";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal<string>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with placeholder.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalWithPlaceholderTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "SolrCloudSearchCoreUrl";
            const string siteCode = "LI";
            const string expected = "https://solr.test.legalintelligence.com/solr/Legal/";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal<string>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with escaped placeholder.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalWithEscapedPlaceholderTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "AccessCodeTemplate_Annotation";
            const string siteCode = "LI";
            const string expected = "ANNOTATION_{0}_{1}";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal<string>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with boolean type key.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalForBooleanValueTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "EnableFeatureXyz";
            const string siteCode = "LI";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal<bool>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with boolean type key.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalForBooleanValueFalseTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "NotEnableFeatureXyz";
            const string siteCode = "LI";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal<bool>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with int type key.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalForIntegerValueTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "KluwerGASSODetailsID";
            const string siteCode = "LI";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal<int>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(125, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with int type key and empty value.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyNullValueTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "NullValue";
            const string siteCode = "LI";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal<int>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(0, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method for TI subsite.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalForTISiteTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "ThemeColorCode";
            const string siteCode = "TI";
            const string expected = "#688CBE";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal<string>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with default value.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalDefaultValueTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "_DefaultThesaurus";
            const string siteCode = "LI";
            const string expected = "LITh";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal(configName, key, siteCode, expected);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with default value.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalDefaultValueOnErrorTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "ConnString";
            const string siteCode = "LI";
            const int expected = 1;

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal(configName, key, siteCode, expected, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with default value.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalDefaultValueWhenOnErrorFalseTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "_DefaultThesaurus";
            const string siteCode = "LI";
            const string expected = "LITh";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            var actual = _target.GetKeyInternal(configName, key, siteCode, expected, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with default value.
        /// Expectation: Method should throw exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void GetKeyInternalKeyNotFoundTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "xxxx";
            const string siteCode = "LI";
            
            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            _target.GetKeyInternal<string>(configName, key, siteCode);
        }

        /// <summary>
        /// Scenario: Test GetKeyInternal method with reload.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetKeyInternalWithReloadTest()
        {
            //Arrange
            const string configName = ConfigurationData.ConfigFileName;
            const string key = "WebsiteBaseURL";
            const string siteCode = "LI";
            const string expected = "http://localhost/LI_Web";

            _mockConfigurationStructure.Setup(x => x.GetBasePath()).Returns(AppDomain.CurrentDomain.BaseDirectory);
            _mockConfigurationStructure.Setup(x => x.IsBaseFolderExist()).Returns(true);
            _mockConfigurationStructure.Setup(x => x.GetWebsiteDirectories()).Returns(TestObjects.TestData.GetWebsiteDirectories());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadConfigFile(AppDomain.CurrentDomain.BaseDirectory + @"WEBSITE_TI\" + ConfigurationData.ConfigFileName)).Returns(TestObjects.TestData.GetTIConfigDocument());
            _mockConfigurationStructure.Setup(x => x.ReadPlaceholderFile(AppDomain.CurrentDomain.BaseDirectory + "Placeholder.xml")).Returns(TestObjects.TestData.GetPlaceholderDocument());

            //Act
            _target.ReloadConfig(configName);
            var actual = _target.GetKeyInternal<string>(configName, key, siteCode);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
