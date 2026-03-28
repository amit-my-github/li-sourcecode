using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Source utility test class
    /// </summary>
    [TestClass]
    public class SourceUtilityTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
        /// Scenario: Gets the source types text test.
        /// </summary>
        [TestMethod]
        public void GetSourceTypesTextTest()
        {
            //Arrange
            const string sourceType = SourceType.Book;
            const string cultureCode = CultureCode.DutchNetherlands;

            //Act
            var actual = SourceUtility.GetSourceTypesText(cultureCode).ContainsKey(sourceType) ? SourceUtility.GetSourceTypesText(cultureCode)[sourceType] : sourceType;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("SourceType_Book", actual);
        }

        /// <summary>
        /// Gets the text test.
        /// </summary>
        [TestMethod]
        public void GetTextTest()
        {
            //Arrange
            const string sourceType = SourceType.Digibieb;
            const string cultureCode = CultureCode.DutchNetherlands;

            //Act
            var actual = SourceUtility.GetText(sourceType, cultureCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("SourceType_Digibieb", actual);
        }

        #endregion
    }
}
