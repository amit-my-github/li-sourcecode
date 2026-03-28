using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace LI.BusinessLayer.Test.AccessCode
{
    /// <summary>
    /// Internal knowhow access configuration reader test class
    /// </summary>
    [TestClass]
    public class InternalKnowhowAccessConfigReaderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IInternalKnowhowAccessConfigReader _target;

        /// <summary>
        /// The mock directory wrapper
        /// </summary>
        private Mock<IDirectoryWrapper> _mockDirectoryWrapper;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

        /// <summary>
        /// The mock internal knowhow access configuration cache
        /// </summary>
        private Mock<IInternalKnowhowAccessConfigCache> _mockInternalKnowhowAccessConfigCache;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDirectoryWrapper = new Mock<IDirectoryWrapper>();
            _mockFileWrapper = new Mock<IFileWrapper>();
            _mockInternalKnowhowAccessConfigCache = new Mock<IInternalKnowhowAccessConfigCache>();
            _target = new InternalKnowhowAccessConfigReader(Core.Common.Constants.SubSiteCode.LegalIntelligence, _mockDirectoryWrapper.Object, _mockFileWrapper.Object, _mockInternalKnowhowAccessConfigCache.Object)
            {
                UiCultureCode = Core.Common.Constants.CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "Configuration" method when file not exist
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetConfigurationWhenFileNotExistTest()
        {
            //Arrange
            const int companyId = 2;
            _mockInternalKnowhowAccessConfigCache.Setup(x => x.GetCache(It.IsAny<int>())).Returns((InternalKnowhowAccessCache)null);
            _mockInternalKnowhowAccessConfigCache.Setup(x => x.PutCache(It.IsAny<InternalKnowhowAccessCache>(), It.IsAny<int>()));
            _mockDirectoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileWrapper.Setup(x => x.ReadXml(It.IsAny<string>())).Returns((XDocument)null);

            //Act
            var actual = _target.GetConfiguration(companyId);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test "Configuration" method when config directory not exist
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetConfigurationWhenConfigDirectoryNotExistTest()
        {
            //Arrange
            const int companyId = 2;
            _mockInternalKnowhowAccessConfigCache.Setup(x => x.GetCache(It.IsAny<int>())).Returns((InternalKnowhowAccessCache)null);
            _mockInternalKnowhowAccessConfigCache.Setup(x => x.PutCache(It.IsAny<InternalKnowhowAccessCache>(), It.IsAny<int>()));
            _mockDirectoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(false);

            //Act
            var actual = _target.GetConfiguration(companyId);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test "Configuration" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetConfigurationTest()
        {
            //Arrange
            const int companyId = 2;
            _mockInternalKnowhowAccessConfigCache.Setup(x => x.GetCache(It.IsAny<int>())).Returns((InternalKnowhowAccessCache)null);
            _mockInternalKnowhowAccessConfigCache.Setup(x => x.PutCache(It.IsAny<InternalKnowhowAccessCache>(), It.IsAny<int>()));
            _mockDirectoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileWrapper.Setup(x => x.ReadXml(It.IsAny<string>())).Returns(GetConfig());

            //Act
            var actual = _target.GetConfiguration(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.CompanyId);
            Assert.AreEqual("Legal Intelligence", actual.CompanyName);
            Assert.AreEqual(2, actual.AccessCodes.Count);
            Assert.AreEqual("Internal_1", actual.AccessCodes.ElementAt(0).AccessCode);
            Assert.AreEqual("all", actual.AccessCodes.ElementAt(0).AllowType);
            Assert.AreEqual(2, actual.AccessCodes.ElementAt(0).SubSiteCodes.Count);
            Assert.AreEqual(0, actual.AccessCodes.ElementAt(0).AllowFilters.Count);
            Assert.AreEqual("Internal_2", actual.AccessCodes.ElementAt(1).AccessCode);
            Assert.AreEqual("restricted", actual.AccessCodes.ElementAt(1).AllowType);
            Assert.AreEqual(null, actual.AccessCodes.ElementAt(1).SubSiteCodes);
            Assert.AreEqual(3, actual.AccessCodes.ElementAt(1).AllowFilters.Count);
            Assert.AreEqual("Department", actual.AccessCodes.ElementAt(1).AllowFilters.ElementAt(0).Attribute);
            Assert.AreEqual("IT", actual.AccessCodes.ElementAt(1).AllowFilters.ElementAt(0).Value);
            Assert.AreEqual("Department", actual.AccessCodes.ElementAt(1).AllowFilters.ElementAt(1).Attribute);
            Assert.AreEqual("Tech", actual.AccessCodes.ElementAt(1).AllowFilters.ElementAt(1).Value);
            Assert.AreEqual("FunctionArea", actual.AccessCodes.ElementAt(1).AllowFilters.ElementAt(2).Attribute);
            Assert.AreEqual("Coding", actual.AccessCodes.ElementAt(1).AllowFilters.ElementAt(2).Value);
        }

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <returns>
        /// Returns Xml document
        /// </returns>
        private static XDocument GetConfig()
        {
            XDocument xmlDoc;
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LI.BusinessLayer.Test.TestResources.2_InternalAccess.xml"))
            {
                xmlDoc = XDocument.Load(stream);
            }
            return xmlDoc;
        }

        #endregion
    }
}
