using LI.BusinessLayer.Search.Profile;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.SearchV2.Profile;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Profile
{
    /// <summary>
    /// Profile parser test class
    /// </summary>
    [TestClass]
    public class ParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IParser _target;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new Parser()
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test ParseAutoFilters with null data 
        /// Expectation: Actual parsed auto filters should be null
        /// </summary>
        [TestMethod]
        public void ParseAutoFiltersNullTest()
        {
            //Arrange 
            var pt = new PrivateObject(typeof(Parser));
            pt.SetField("_extendedResult", null);

            //Act
            var actual = pt.Invoke("ParseAutoFilters", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test ParseAutoFilters with valid data 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ParseAutoFiltersValidDataTest()
        {
            //Arrange 
            var pt = new PrivateObject(typeof(Parser));
            pt.SetField("_extendedResult", ExtendedResultWithAutoFilter);

            //Act
            var actual = (ICollection<AutoFilterInformation>)pt.Invoke("ParseAutoFilters", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("NJ", actual.ElementAt(0).Text);
            Assert.AreEqual(false, actual.ElementAt(0).IsNegative);
            Assert.AreEqual("NJF", actual.ElementAt(1).Text);
            Assert.AreEqual(true, actual.ElementAt(1).IsNegative);
        }

        /// <summary>
        /// Scenario: Test ParsePowerFilters with null data
        /// Expectation: Actual parsed power filters should be null
        /// </summary>
        [TestMethod]
        public void ParsePowerFiltersNullTest()
        {
            //Arrange 
            var pt = new PrivateObject(typeof(Parser));
            pt.SetField("_extendedResult", null);

            //Act
            var actual = pt.Invoke("ParsePowerFilters", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test ParsePowerFilters with valid data
        /// Expectation: Actual parsed power filters should not be null, count should be two and first element should be "Hoge raad"
        /// </summary>
        [TestMethod]
        public void ParsePowerFilterValidDataTest()
        {
            //Arrange 
            var pt = new PrivateObject(typeof(Parser));
            pt.SetField("_extendedResult", ExtendedResultWithAllProperty);

            //Act
            var actual = (ICollection<string>)pt.Invoke("ParsePowerFilters", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("32440", actual.ElementAt(0));
            Assert.AreEqual("Hoge Raad", actual.ElementAt(1));
            Assert.AreEqual("NJ", actual.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test ParseReferences with null data
        /// Expectation: Actual parsed references should be null 
        /// </summary>
        [TestMethod]
        public void ParseReferencesWithNullDataTest()
        {
            //Arrange 
            var po = new PrivateObject(typeof(Parser));
            po.SetField("_extendedResult", null);

            //Act
            var actual = po.Invoke("ParseReferences", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test ParseReferences with valid data
        /// Expectation: Actual parsed references should not be null, count should be one and value should be "auteurswet"
        /// </summary>
        [TestMethod]
        public void ParseReferencesWithValidDataTest()
        {
            //Arrange 
            var po = new PrivateObject(typeof(Parser));
            po.SetField("_extendedResult", ExtendedResultWithAllProperty);
            po.SetField("_extendedQueryTerms", ExtendedResultWithAllProperty.QueryTerms.Select(x => new ExtendedQueryTerm
            {
                QueryTerms = x
            }).ToList());

            //Act
            var actual = (ICollection<ThesaurusTerm>)po.Invoke("ParseReferences", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);


            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Auteurswet", actual.ElementAt(0).Term);
            Assert.IsNotNull(actual.ElementAt(0).Synonyms);
            Assert.AreEqual(2, actual.ElementAt(0).Synonyms.Count);
            Assert.AreEqual("1401 BW oud", actual.ElementAt(0).Synonyms.ElementAt(0));
            Assert.AreEqual("1401 OBW", actual.ElementAt(0).Synonyms.ElementAt(1));
            Assert.AreEqual("Burgerlijk Wetboek Boek 6 - Artikel 162", actual.ElementAt(1).Term);
            Assert.IsNotNull(actual.ElementAt(1).Synonyms);
            Assert.AreEqual(2, actual.ElementAt(1).Synonyms.Count);
            Assert.AreEqual("1402 OBW", actual.ElementAt(1).Synonyms.ElementAt(0));
            Assert.AreEqual("inbreuk op een recht", actual.ElementAt(1).Synonyms.ElementAt(1));

        }

        /// <summary>
        /// Scenario: Test ParseOtherTerms with null data
        /// Expectation: Actual parsed other terms count should be zero
        /// </summary>
        [TestMethod]
        public void ParseOtherTermsWithNullDataTest()
        {
            //Arrange 
            var po = new PrivateObject(typeof(Parser));
            po.SetField("_extendedResult", null);

            //Act
            var actual = (ICollection<Term>)po.Invoke("ParseOtherTerms", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test ParseOtherTerms with valid data
        /// Expectation: Actual parsed other terms should not be null, count should be one and value should be "recht"
        /// </summary>
        [TestMethod]
        public void ParseOtherTermsWithValidDataTest()
        {
            //Arrange 
            var po = new PrivateObject(typeof(Parser));
            po.SetField("_extendedResult", ExtendedResultWithAllProperty);
            po.SetField("_extendedQueryTerms", ExtendedResultWithAllProperty.QueryTerms.Select(x => new ExtendedQueryTerm
            {
                QueryTerms = x, IsMapped = string.Equals(x.Id, ExtendedResultElement.DocumentReference, StringComparison.OrdinalIgnoreCase) || string.Equals(x.Id, ExtendedResultElement.ParliamentaryDossier, StringComparison.OrdinalIgnoreCase)
            }).ToList());

            //Act
            var actual = (ICollection<Term>)po.Invoke("ParseOtherTerms", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.Count);
            Assert.AreEqual("recht", actual.ElementAt(0).Value);
            Assert.AreEqual(true, actual.ElementAt(0).IsNegative);
            Assert.IsNotNull(actual.ElementAt(0).Field);
            Assert.AreEqual("word", actual.ElementAt(0).Field);

            Assert.AreEqual("civil recht", actual.ElementAt(2).Value);
            Assert.AreEqual(false, actual.ElementAt(2).IsNegative);
            Assert.IsNotNull(actual.ElementAt(2).Field);
            Assert.AreEqual("phrase", actual.ElementAt(2).Field);
            
            Assert.AreEqual("3", actual.ElementAt(3).Value);
            Assert.IsNotNull(actual.ElementAt(3).Field);
            Assert.AreEqual("NUMBER_IGNORE", actual.ElementAt(3).Field);

            Assert.AreEqual("12", actual.ElementAt(4).Value);
            Assert.IsNotNull(actual.ElementAt(4).Field);
            Assert.AreEqual("NUMBER", actual.ElementAt(4).Field);

            Assert.AreEqual("lid", actual.ElementAt(5).Value);
            Assert.IsNotNull(actual.ElementAt(5).Field);
            Assert.AreEqual("LABEL_SUB", actual.ElementAt(5).Field);

            Assert.AreEqual("Hoge Raad", actual.ElementAt(6).Value);
            Assert.IsNotNull(actual.ElementAt(6).Field);
            Assert.AreEqual("Instantie", actual.ElementAt(6).Field);

            Assert.AreEqual("2001", actual.ElementAt(7).Value);
            Assert.IsNotNull(actual.ElementAt(7).Field);
            Assert.AreEqual("DD_YEAR", actual.ElementAt(7).Field);
        }

        /// <summary>
        /// Scenario: Test Parse with null data
        /// Expectation: Actual output should contain
        /// </summary>
        [TestMethod]
        public void ParseWithNullTest()
        {
            //Act
            var actual = _target.Parse(null);

            //Assert
            Assert.IsNull(actual);
        }


        /// <summary>
        /// Scenario: Test Parse with valid data
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void ParseWithValidTest()
        {
            //Act
            var actual = _target.Parse(ExtendedResultWithAllProperty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.AutoFilters);
            Assert.AreEqual(0, actual.AutoFilters.Count);
            Assert.IsNotNull(actual.PowerFilters);
            Assert.AreEqual(3, actual.PowerFilters.Count);
            Assert.AreEqual("32440", actual.PowerFilters.ElementAt(0));
            Assert.IsNotNull(actual.References);
            Assert.AreEqual(2, actual.References.Count);
            Assert.AreEqual("Auteurswet", actual.References.ElementAt(0).Term);
            Assert.IsNotNull(actual.References.ElementAt(0).Synonyms);
            Assert.AreEqual(2, actual.References.ElementAt(0).Synonyms.Count);
            Assert.AreEqual("1401 BW oud", actual.References.ElementAt(0).Synonyms.ElementAt(0));
            Assert.AreEqual("1401 OBW", actual.References.ElementAt(0).Synonyms.ElementAt(1));
            Assert.AreEqual("Burgerlijk Wetboek Boek 6 - Artikel 162", actual.References.ElementAt(1).Term);
            Assert.IsNotNull(actual.References.ElementAt(1).Synonyms);
            Assert.AreEqual(2, actual.References.ElementAt(1).Synonyms.Count);
            Assert.AreEqual("1402 OBW", actual.References.ElementAt(1).Synonyms.ElementAt(0));
            Assert.AreEqual("inbreuk op een recht", actual.References.ElementAt(1).Synonyms.ElementAt(1));
            Assert.IsNotNull(actual.OtherTerms);
            Assert.AreEqual(10, actual.OtherTerms.Count);
            Assert.AreEqual("recht", actual.OtherTerms.ElementAt(0).Value);
            Assert.IsNotNull(actual.ThesaurusTerms);
            Assert.AreEqual(1, actual.ThesaurusTerms.Count);
            Assert.AreEqual("onrechtmatige daad", actual.ThesaurusTerms.ElementAt(0).Term);
            Assert.IsNotNull(actual.ThesaurusTerms.ElementAt(0).NarrowTerms);
            Assert.AreEqual(2, actual.ThesaurusTerms.ElementAt(0).NarrowTerms.Count);
            Assert.AreEqual("strijd met maatschappelijke betamelijkheid", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Term);
            Assert.IsNotNull(actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms);
            Assert.AreEqual(1, actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms.Count);
            Assert.AreEqual("rechtsinbreuk", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(0).Synonyms.ElementAt(0));
            Assert.AreEqual("onredelijke opoffering andermans belang", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Term);
            Assert.IsNotNull(actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Synonyms);
            Assert.AreEqual(1, actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Synonyms.Count);
            Assert.AreEqual("onrechtmatige handeling", actual.ThesaurusTerms.ElementAt(0).NarrowTerms.ElementAt(1).Synonyms.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test ParseThesaurusTerms with null data
        /// Expectation:  Actual parsed thesaurus terms should be null 
        /// </summary>
        [TestMethod]
        public void ParseThesaurusTermWithNullDataTest()
        {
            //Arrange 
            var po = new PrivateObject(typeof(Parser));
            po.SetField("_extendedResult", null);

            //Act
            var actual = po.Invoke("ParseThesaurusTerms", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test ParseThesaurusTerms with valid data
        /// Expectation: Actual parsed thesaurus terms should not be null, count should be one and value should be "fiets" with two narorw terms
        /// </summary>
        [TestMethod]
        public void ParseThesaurusTermsWithValidDataTest()
        {
            //Arrange 
            var po = new PrivateObject(typeof(Parser));
            po.SetField("_extendedResult", ExtendedResultWithAllProperty);
            po.SetField("_extendedQueryTerms", ExtendedResultWithAllProperty.QueryTerms.Select(x => new ExtendedQueryTerm
            {
                QueryTerms = x
            }).ToList());

            //Act
            var actual = (ICollection<ThesaurusTerm>)po.Invoke("ParseThesaurusTerms", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.IsNotNull(actual.ElementAt(0).Term);
            Assert.AreEqual("onrechtmatige daad", actual.ElementAt(0).Term);
            Assert.IsNotNull(actual.ElementAt(0).NarrowTerms);
            Assert.AreEqual(2, actual.ElementAt(0).NarrowTerms.Count);
        }

        /// <summary>
        /// Scenario: Test IsNegativeOccur
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void IsNegativeOccurTest()
        {
            //Arrange
            const string occur = "-";

            //Act
            var actual = Parser.IsNegativeOccur(occur);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test IsNegativeOccur with null
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void IsNegativeOccurWithNullTest()
        {
            //Act
            var actual = Parser.IsNegativeOccur(null);

            //Assert
            Assert.IsFalse(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the extended result with automatic filter.
        /// </summary>
        /// <value>
        /// The extended result with automatic filter.
        /// </value>
        private static ExtendedResult ExtendedResultWithAutoFilter
        {
            get
            {
                var extendedResult = new ExtendedResult();
                extendedResult.AutoFilters.AddRange(new List<AutoFilter> { new AutoFilter { Id = "Source/1", Filter = "Source:NJ", Value = "NJ" }, new AutoFilter { Id = "Source/2", Filter = "Source:NJF", Value = "NJF", Occur = "-" } });
                return extendedResult;
            }
        }

        /// <summary>
        /// Gets the extended result with all property.
        /// </summary>
        /// <value>
        /// The extended result with all property.
        /// </value>
        private static ExtendedResult ExtendedResultWithAllProperty
        {
            get
            {
                var extendedResult = new ExtendedResult();
                extendedResult.PowerFilters.AddRange(new List<PowerFilter> { new PowerFilter { Id = "Instantie/10009", Filter = "IssuingInstitution:Hoge Raad", Value = "Hoge Raad" }, new PowerFilter { Id = "Source/1", Filter = "Source:NJ", Value = "NJ" }, new PowerFilter { Id = "PARL_DOSSIER", Value = "DOCREF:ParlDossierNumber:32440", Filter = "ParlDossierNumber:32440" }});

                var conceptPosition = new List<Position> { new Position { Start = 0, End = 10 } };
                var concept = new Concept { Id = "DocRef/11109", Term = "Auteurswet" };
                concept.Positions.AddRange(conceptPosition);
                concept.Synonyms.AddRange(new List<string> { "1401 BW oud", "1401 OBW" });
                var concept3 = new Concept { Id = "LLT_LA/823157", Term = "Burgerlijk Wetboek Boek 6 - Artikel 162" };
                concept3.Synonyms.AddRange(new List<string> { "1402 OBW", "inbreuk op een recht" });
                concept3.Positions.AddRange(conceptPosition);
                var concept4 = new Concept { Id = "DocRef/11109", Term = "Auteurswet" };
                concept4.Synonyms.AddRange(new List<string> { "1401 BW oud", "1401 OBW" });
                concept4.Positions.AddRange(conceptPosition);

                var queryterm = new QueryTerm { Id = ExtendedResultElement.DocumentReference };
                queryterm.Concepts.AddRange(new List<Concept> { concept, concept3, concept4 });
                extendedResult.QueryTerms.AddRange(new List<QueryTerm> { queryterm });

                queryterm = new QueryTerm { Id = ExtendedResultElement.Concept + "/test" };
                queryterm.Concepts.Add(new Concept { Id = "term", Term = "DOCREF:ParlDossierNumber:32440", Occur = "+" });
                extendedResult.QueryTerms.Add(queryterm);

                queryterm = new QueryTerm { Id = ExtendedResultElement.ParliamentaryDossier };
                queryterm.Concepts.Add(new Concept { Id = "concept/test", Term = "DOCREF:ParlDossierNumber:32440", Occur = "+" });
                extendedResult.QueryTerms.Add(queryterm);

                conceptPosition = new List<Position> { new Position { Start = 11, End = 16 } };
                concept = new Concept { Term = "recht", Occur = "-" };
                concept.Positions.AddRange(conceptPosition);
                queryterm = new QueryTerm { Id = "word" };
                queryterm.Concepts.AddRange(new List<Concept> { concept });
                extendedResult.QueryTerms.Add(queryterm);

                conceptPosition = new List<Position> { new Position { Start = 39, End = 43 } };
                concept = new Concept { Id = "term", Term = "2001" };
                concept.Positions.AddRange(conceptPosition);
                queryterm = new QueryTerm { Id = "DD_YEAR" };
                queryterm.Concepts.AddRange(new List<Concept> { concept });
                extendedResult.QueryTerms.Add(queryterm);

                conceptPosition = new List<Position> { new Position { Start = 44, End = 46 } };
                concept = new Concept { Term = "12" };
                concept.Positions.AddRange(conceptPosition);
                queryterm = new QueryTerm { Id = ExtendedResultElement.Number };
                queryterm.Concepts.AddRange(new List<Concept> { concept });
                extendedResult.QueryTerms.Add(queryterm);

                conceptPosition = new List<Position> { new Position { Start = 47, End = 50 } };
                concept = new Concept { Term = "lid" };
                concept.Positions.AddRange(conceptPosition);
                queryterm = new QueryTerm { Id = ExtendedResultElement.Section };
                queryterm.Concepts.AddRange(new List<Concept> { concept });
                extendedResult.QueryTerms.Add(queryterm);

                conceptPosition = new List<Position> { new Position { Start = 51, End = 52 } };
                concept = new Concept { Term = "3" };
                concept.Positions.AddRange(conceptPosition);
                queryterm = new QueryTerm { Id = ExtendedResultElement.SectionNumber };
                queryterm.Concepts.AddRange(new List<Concept> { concept });
                extendedResult.QueryTerms.Add(queryterm);

                conceptPosition = new List<Position> { new Position { Start = 54, End = 65 } };
                concept = new Concept { Term = "civil recht" };
                concept.Positions.AddRange(conceptPosition);
                queryterm = new QueryTerm { Id = "phrase" };
                queryterm.Concepts.AddRange(new List<Concept> { concept });
                extendedResult.QueryTerms.Add(queryterm);

                var narrowTerms = new List<Concept> { new Concept { Id = "LITh/793061", Term = "strijd met maatschappelijke betamelijkheid" } };
                narrowTerms.ElementAt(0).Synonyms.AddRange(new List<string> { "rechtsinbreuk" });
                var childNarrowTerm = new List<Concept> { new Concept { Id = "LITh/793066", Term = "onredelijke opoffering andermans belang" } };
                childNarrowTerm.ElementAt(0).Synonyms.AddRange(new List<string> { "onrechtmatige handeling" });
                narrowTerms[0].NarrowTerms.AddRange(childNarrowTerm);
                conceptPosition = new List<Position> { new Position { Start = 17, End = 30 }, new Position { Start = 31, End = 35 } };
                concept = new Concept { Id = "LITh/793051", Term = "onrechtmatige daad" };
                concept.NarrowTerms.AddRange(narrowTerms);
                concept.Positions.AddRange(conceptPosition);
                conceptPosition = new List<Position> { new Position { Start = 36, End = 38 } };
                var concept1 = new Concept { Id = "Instantie/10009", Term = "Hoge Raad" };
                concept1.Positions.AddRange(conceptPosition);
                var concept2 = new Concept { Term = "recht" };
                concept2.Positions.AddRange(conceptPosition);
                queryterm = new QueryTerm { Id = "concept" };
                queryterm.Concepts.AddRange(new List<Concept> { concept2, concept, concept1 });
                extendedResult.QueryTerms.Add(queryterm);

                return extendedResult;
            }
        }

        #endregion
    }
}
