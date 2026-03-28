using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.SolrClient.Test.Extensions
{
    /// <summary>
    /// Highlighted document extensions test class
    /// </summary>
    [TestClass]
    public class HighlightedDocumentExtensionsTest : TestBase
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

        #region Test methods

        /// <summary>
        /// Scenario: Test for GetTexts extension method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetTextsTest()
        {
            //Arrange
            var result = new SolrResult
                {
                    NumberFound = 1,
                    HighlightedDocuments = new List<HighlightedDocument>
                        {
                            new HighlightedDocument
                                {
                                    Id = "5342455",
                                    Fields = new Dictionary<string, ICollection<string>>
                                        {
                                            {"Title_Text", new Collection<string> {"Diefstal en <em>poging</em> diefstal <em>fiets</em>."}},
                                            {"Text_Text_2", new Collection<string> {"Rechtspraak.nl. Uitspraken . ECLI:NL:GHAMS:2016:3414 . Strafrecht . Diefstal en <em>poging</em> diefstal <em>fiets</em>."}}
                                        }
                                },
                            new HighlightedDocument
                                {
                                    Id = "5342353",
                                    Fields = new Dictionary<string, ICollection<string>>
                                        {
                                            {"Title_Text", new Collection<string> {"Uitspraken en <em>poging</em> diefstal <em>fiets</em>."}},
                                            {"Text_Text_2", new Collection<string> {"ECLI:NL:GHAMS:2016:3414 . Strafrecht . Diefstal en <em>poging</em> diefstal <em>fiets</em>."}}
                                        }
                                }
                        }
                };
            const string id = "5342353";
            const string fieldName = "Text_Text_2";

            //Act
            var actual = result.HighlightedDocuments.GetTexts(id, fieldName);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("ECLI:NL:GHAMS:2016:3414 . Strafrecht . Diefstal en <em>poging</em> diefstal <em>fiets</em>.", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test for GetTexts extension method with null
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetTextsNullTest()
        {
            //Arrange
            var result = new SolrResult
            {
                NumberFound = 1
            };
            const string id = "5342353";
            const string fieldName = "Text_Text_2";

            //Act
            var actual = result.HighlightedDocuments.GetTexts(id, fieldName);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test for GetTexts extension method where document not exist
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetTextsWhenDocumentNotExistTest()
        {
            //Arrange
            var result = new SolrResult
                {
                    NumberFound = 1,
                    HighlightedDocuments = new List<HighlightedDocument>
                        {
                            new HighlightedDocument
                                {
                                    Id = "5342455",
                                    Fields = new Dictionary<string, ICollection<string>>
                                        {
                                            {"Title_Text", new Collection<string> {"Diefstal en <em>poging</em> diefstal <em>fiets</em>."}},
                                            {"Text_Text_2", new Collection<string> {"Rechtspraak.nl. Uitspraken . ECLI:NL:GHAMS:2016:3414 . Strafrecht . Diefstal en <em>poging</em> diefstal <em>fiets</em>."}}
                                        }
                                }
                        }
                };
            const string id = "5342353";
            const string fieldName = "Text_Text_2";

            //Act
            var actual = result.HighlightedDocuments.GetTexts(id, fieldName);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test for GetTexts extension method when field not exist
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetTextsWhenFieldNotExistTest()
        {
            //Arrange
            var result = new SolrResult
            {
                NumberFound = 1,
                HighlightedDocuments = new List<HighlightedDocument>
                        {
                            new HighlightedDocument
                                {
                                    Id = "5342455",
                                    Fields = new Dictionary<string, ICollection<string>>
                                        {
                                            {"Title_Text", new Collection<string> {"Diefstal en <em>poging</em> diefstal <em>fiets</em>."}},
                                            {"Text_Text_2", new Collection<string> {"Rechtspraak.nl. Uitspraken . ECLI:NL:GHAMS:2016:3414 . Strafrecht . Diefstal en <em>poging</em> diefstal <em>fiets</em>."}}
                                        }
                                }
                        }
            };
            const string id = "5342455";
            const string fieldName = "Text_Text_3";

            //Act
            var actual = result.HighlightedDocuments.GetTexts(id, fieldName);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        #endregion
    }
}
