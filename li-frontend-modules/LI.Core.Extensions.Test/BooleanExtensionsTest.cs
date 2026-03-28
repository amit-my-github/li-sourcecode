using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Boolean extensions test class
    /// </summary>
    [TestClass]
    public class BooleanExtensionsTest : TestBase
    {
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
        /// Scenario: Test "ToYesNo" method with boolean data
        /// Expectation: Method should return "Yes"
        ///</summary>
        [TestMethod]
        public void ToYesTest()
        {
            //Arrange 
            const bool value = true;

            //Act
            var actual = value.ToYesNo();

            //Assert
            Assert.AreEqual("Yes", actual);
        }

        /// <summary>
        /// Scenario: Test "ToYesNo" method with boolean data
        /// Expectation: Method should return "No"
        ///</summary>
        [TestMethod]
        public void ToNoTest()
        {
            //Arrange 
            const bool value = false;

            //Act
            var actual = value.ToYesNo();

            //Assert
            Assert.AreEqual("No", actual);
        }

        #endregion
    }
}
