using LI.Core.Test.Common;
using LI.Core.Test.TestConfiguration;
using LI.Core.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Text
{
    /// <summary>
    /// Iso latin1 accent filter test class
    /// </summary>
    [TestClass]
    public class IsoLatin1AccentFilterTest : TestBase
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

        /// <summary>
        /// Scenario: Remove accent from characters
        /// Expectation: Result should not be null. Accent should be removed from characters.
        /// </summary>
        [TestMethod]
        public void RemoveAccentsTest()
        {
            //Arrange 
            const string expected = "Test-AAAAAAAECEEEEIIIIDNOOOOOOUUUUYTHssaaaaaaaeceeeeiiiidnoooooouuuuythYOEoe";

            //Act
            var actual = IsoLatin1AccentFilter.RemoveAccents(TestData.TextWithAccents);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Accent are not removed");
        }

        /// <summary>
        /// Scenario: Remove accent from empty string
        /// Expectation: Result should return empty string.
        /// </summary>
        [TestMethod]
        public void RemoveAccentsEmptyStringTest()
        {
            //Act
            var actual = IsoLatin1AccentFilter.RemoveAccents(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual, "String are not empty");
        }
    }
}