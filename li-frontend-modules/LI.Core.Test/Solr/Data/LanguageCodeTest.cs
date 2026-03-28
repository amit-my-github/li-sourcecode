using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Solr.Data
{
    /// <summary>
    /// Language code test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LanguageCodeTest : TestBase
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
        /// Scenario: Test GetCultureCode method for Dutch Belgium
        /// Expectation: Result should be nl-BE.
        /// </summary>
        [TestMethod]
        public void GetCultureCodeForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageCode.GetCultureCode(LanguageCode.DutchBelgium);

            //Assert
            Assert.AreEqual(CultureCode.DutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetCultureCode method for FrenchBelgium
        /// Expectation: Result should be fr-BE.
        /// </summary>
        [TestMethod]
        public void GetCultureCodeForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageCode.GetCultureCode(LanguageCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(CultureCode.FrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetCultureCode method for English United States
        /// Expectation: Result should be en-US.
        /// </summary>
        [TestMethod]
        public void GetCultureCodeForEnglishUnitedStatesTest()
        {
            //Act
            var actual = LanguageCode.GetCultureCode(LanguageCode.EnglishUnitedStates);

            //Assert
            Assert.AreEqual(CultureCode.EnglishUnitedStates, actual);
        }

        #endregion
    }
}
