using LI.Web.Core.HealthCheck;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;

namespace LI.Web.Test.Core.HealthCheck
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
            _target = new BuildInfoReader(MockFileWrapper);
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
            const string buildInfoPath = "D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.Web\\build.txt";
            MockFileWrapper.Expect(x => x.Exists(buildInfoPath)).Return(true).IgnoreArguments();
            MockFileWrapper.Expect(x => x.ReadAllText(buildInfoPath)).Return("LI-DEV-1").IgnoreArguments();
            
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
            const string buildInfoPath = "D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.Web\\build.txt";
            MockFileWrapper.Expect(x => x.Exists(buildInfoPath)).Return(false).IgnoreArguments();
            
            //Act
            var actual = _target.GetFileContent();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedContent, actual);
        }

        #endregion  
    }
}