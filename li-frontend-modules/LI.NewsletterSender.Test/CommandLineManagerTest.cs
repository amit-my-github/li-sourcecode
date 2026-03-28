using LI.NewsletterSender.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.NewsletterSender.Test
{
    /// <summary>
    /// Command line manager test class.
    /// </summary>
    [TestClass]
    public class CommandLineManagerTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private ICommandLineManager _target;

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
            _target = new CommandLineManager
            {
                Logger = MockLogger.Object
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for verifying command line arguments with dossier ids. 
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseDossierIdsTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = { "dossierId:100,101" };

            //Act
            var actual = _target.Parser(expectedcmdlineArguments);

            //Assert
            Assert.IsTrue(actual);
            Assert.AreEqual(2, _target.DossierIds.Count);
        }

        /// <summary>
        /// Scenario: Test method for parse command line arguments with invalid arguments
        /// Expectation: Expected result should be false
        ///</summary>
        [TestMethod]
        public void ParseWithInvalidArgumentsTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = { "dossier:100" };

            //Act
            var actual = _target.Parser(expectedcmdlineArguments);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Method for verifying a command line arguments with null.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void CommandLineArgumentTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = null;

            //Act
            // ReSharper disable ExpressionIsAlwaysNull
            var actual = _target.Parser(expectedcmdlineArguments);
            // ReSharper restore ExpressionIsAlwaysNull

            //Assert
            Assert.AreEqual(true, actual);
        }

        #endregion
    }
}
