using LI.BusinessLayer.HealthCheck;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.HealthCheck
{
    /// <summary>
    /// Build information reader test class
    /// </summary>
    [TestClass]
    public class BuildInfoReaderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBuildInfoReader _target;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockIFileWrapper;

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
            _mockIFileWrapper = new Mock<IFileWrapper>();
            _target = new BuildInfoReader(_mockIFileWrapper.Object)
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
        /// Scenario: Test method for get file content
        /// Expectation: File content should be return as expected. 
        /// </summary>
        [TestMethod]
        public void GetFileContentTest()
        {
            //Arrange 
            const string expectedContent = "LI-DEV-1";
            _mockIFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockIFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns("LI-DEV-1");

            //Act
            var actual = _target.GetFileContent();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedContent, actual);

        }

        /// <summary>
        /// Scenario: Test method for get file content when file not exists
        /// Expectation: File content should be return as expected. 
        /// </summary>
        [TestMethod]
        public void GetFileContentWhenFileNotExistTest()
        {
            //Arrange 
            var expectedContent = string.Empty;
            _mockIFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(false);

            //Act
            var actual = _target.GetFileContent();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedContent, actual);
        }

        #endregion  
    }
}