using LI.AlertsSender.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.AlertsSender.Test
{
    /// <summary>
    /// Publication title caching test class
    /// </summary>
    [TestClass]
    public class PublicationTitleCachingTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private PublicationTitleCaching _target;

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
            _target = new PublicationTitleCaching
            {
                PublicationsTitle = MockPublicationsTitle.Object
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
        /// Scenario: Method for verifying a retrieval of publication titles
        /// Expectation: Publication title list should not be null.
        ///</summary>
        [TestMethod]
        public void PublicationTitleTest()
        {
            //Arrange
            MockPublicationsTitle.Setup(x => x.GetPublicationTitles()).Returns(Common.TestData.PublicationTitle);

            //Act
            var actual = _target.GetPublicationTitle(It.IsAny<string>());
            var cached = _target.GetPublicationTitle(It.IsAny<string>());

            //Assert
            Assert.AreEqual(actual.Count, Common.TestData.PublicationTitle.Count, "Expected count should be same");
            Assert.AreEqual(cached.Count, Common.TestData.PublicationTitle.Count, "Expected count should be same");

        }

        #endregion
    }
}
