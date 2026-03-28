using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Power filter generator test class
    /// </summary>
    [TestClass]
    public class PowerFilterGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPowerFilterGenerator _target;

        #endregion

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
            _target = new PowerFilterGenerator(SubSiteCode.LegalIntelligence)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test "Generate" method with empty list.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateEmptyListTest()
        {
            //Arrange
            _target.AppliedFilters.Clear();
            var result = new SolrResult();

            //Act
            var actual = _target.Generate(result);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "Generate" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateTest()
        {
            //Arrange
            _target.AppliedFilters.Clear();
            _target.AppliedFilters.Add("Source:AB");
            var result = new SolrResult
            {
                NumberFound = 100,
                FacetQueries = new Dictionary<string, int>
                {
                    {"DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]", 7},
                    {"IssuingInstitution:Hoge\\ Raad", 56},
                    {"Source:NJ", 10},
                    {"Source:AB", 3},
                    {"ParlDossierNumber:32440", 1}
                },
                ExtendedResult = new ExtendedResult()
            };
            result.ExtendedResult.PowerFilters.AddRange(new List<PowerFilter>
            {
                new PowerFilter { Id = "DD_YEAR/4", Value = "2010", Filter = "DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]" },
                new PowerFilter { Id = "Instantie/10009", Value = "Hoge Raad", Filter = "IssuingInstitution:Hoge\\ Raad" },
                new PowerFilter { Id = "Source/1", Value = "NJ", Filter = "Source:NJ" },
                new PowerFilter { Id = "Source/50", Value = "AB", Filter = "Source:AB" },
                new PowerFilter { Id = "PARL_DOSSIER", Value = "DOCREF:ParlDossierNumber:32440", Filter = "ParlDossierNumber:32440" }
            });
             
               
            //Act
            var actual = _target.Generate(result);

            //Assert
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual("2010", actual.ElementAt(0).DisplayText);
            Assert.AreEqual(7, actual.ElementAt(0).Count);
            Assert.AreEqual("/*2010*/DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]", actual.ElementAt(0).Filter);
            Assert.AreEqual(PowerFilterGroup.Date, actual.ElementAt(0).GroupText);

            Assert.AreEqual("32440", actual.ElementAt(1).DisplayText);
            Assert.AreEqual(1, actual.ElementAt(1).Count);
            Assert.AreEqual("/*32440*/ParlDossierNumber:32440", actual.ElementAt(1).Filter);
            Assert.AreEqual(PowerFilterGroup.ParliamentDossierNumber, actual.ElementAt(1).GroupText);

            Assert.AreEqual("Hoge Raad", actual.ElementAt(2).DisplayText);
            Assert.AreEqual(56, actual.ElementAt(2).Count);
            Assert.AreEqual("/*Hoge Raad*/IssuingInstitution:Hoge\\ Raad", actual.ElementAt(2).Filter);
            Assert.AreEqual(PowerFilterGroup.IssuingInstitution, actual.ElementAt(2).GroupText);

            Assert.AreEqual("NJ", actual.ElementAt(3).DisplayText);
            Assert.AreEqual(10, actual.ElementAt(3).Count);
            Assert.AreEqual("/*NJ*/Source:NJ", actual.ElementAt(3).Filter);
            Assert.AreEqual(PowerFilterGroup.Source, actual.ElementAt(3).GroupText);
        }

        #endregion
    }
}
