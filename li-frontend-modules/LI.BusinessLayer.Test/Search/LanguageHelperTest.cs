using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Language helper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LanguageHelperTest : TestBase
    {
        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
        /// Scenario: Test "GetLanguageCodeFilterForDocumentSearch" for Dutch Belgium.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLanguageCodeFilterForDocumentSearchForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageHelper.GetLanguageCodeFilterForDocumentSearch(CultureCode.DutchBelgium);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LanguageCode:(\"NL_BE\" OR \"EN_US\")", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test "GetLanguageCodeFilterForDocumentSearch" for French Belgium.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLanguageCodeFilterForDocumentSearchForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageHelper.GetLanguageCodeFilterForDocumentSearch(CultureCode.FrenchBelgium);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LanguageCode:(\"FR_BE\" OR \"EN_US\")", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test "GetLanguageCodeFilterForDocumentSearch" for Dutch Netherlands.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLanguageCodeFilterForDocumentSearchForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageHelper.GetLanguageCodeFilterForDocumentSearch(CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLanguageCodeFilterForDocumentSearch" for English United States.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLanguageCodeFilterForDocumentSearchForEnglishUnitedStatesTest()
        {
            //Act
            var actual = LanguageHelper.GetLanguageCodeFilterForDocumentSearch(CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLanguageCodeFilterForSource" for Dutch Belgium.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLanguageCodeFilterForSourceForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageHelper.GetLanguageCodeFilterForSource(CultureCode.DutchBelgium);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LanguageCode:(\"NL_BE\")", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test "GetLanguageCodeFilterForSource" for French Belgium.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLanguageCodeFilterForSourceForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageHelper.GetLanguageCodeFilterForSource(CultureCode.FrenchBelgium);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LanguageCode:(\"FR_BE\")", QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test "GetLanguageCodeFilterForSource" for Dutch Netherlands.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLanguageCodeFilterForSourceForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageHelper.GetLanguageCodeFilterForSource(CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLanguageCodeFilterForSource" for English United States.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLanguageCodeFilterForSourceForEnglishUnitedStatesTest()
        {
            //Act
            var actual = LanguageHelper.GetLanguageCodeFilterForSource(CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetCultureCode".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetCultureCodeTest()
        {
            //Arrange
            var document = new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "17992487"),
                    new DocumentField(SearchIndex.LanguageCode, LanguageCode.DutchBelgium)
                }
            };

            //Act
            var actual = LanguageHelper.GetCultureCode(document, CultureCode.EnglishUnitedStates);

            //Assert
            Assert.AreEqual(CultureCode.DutchBelgium ,actual);
        }

        /// <summary>
        /// Scenario: Test "GetCultureCode" when LanguageCode not exist in document.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetCultureCodeWhenLanguageCodeNotExistInDocumentTest()
        {
            //Arrange
            var document = new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "17992487")
                }
            };

            //Act
            var actual = LanguageHelper.GetCultureCode(document, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(CultureCode.DutchNetherlands, actual);
        }

        #endregion
    }
}