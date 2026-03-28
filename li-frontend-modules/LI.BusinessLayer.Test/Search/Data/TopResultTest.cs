using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants.Search;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.Data
{
    /// <summary>
    /// Top result test class
    /// </summary>
    [TestClass]
    public class TopResultTest : TestBase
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
        /// Scenario: Test method for constructor.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void TopResultConstructorTest()
        {
            //Act
            var topResult = new BusinessLayer.Search.Data.TopResult("SearchNumber:BWBR0001840");

            //Assert
            Assert.AreEqual("SearchNumber", topResult.Field);
            Assert.AreEqual("BWBR0001840", topResult.Value);
        }

        /// <summary>
        /// Scenario: Test method for constructor with null.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.BusinessLayer.Search.Data.TopResult")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TopResultConstructorWithNullTest()
        {
            //Act            
            _ = new BusinessLayer.Search.Data.TopResult(null);
        }

        /// <summary>
        /// Scenario: Test method for "IsMatch".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void IsMatchTest()
        {
            //Arrange
            var target = new BusinessLayer.Search.Data.TopResult("SearchNumber:BWBR0001840");
            var document = new SolrDocument
                {
                    Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "13745137"),
                            new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|020_Wet- en regelgeving"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                            new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                            new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "Grondwet"),
                            new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 15.255177, typeof (float?))
                        }
                };
            const bool expected = true;

            //Act
            var actual = target.IsMatch(document);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsMatch".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void IsMatchWithMultivaluedFieldTest()
        {
            //Arrange
            var target = new BusinessLayer.Search.Data.TopResult("LawArea:Staats- en bestuursrecht");
            var document = new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "13745137"),
                            new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|020_Wet- en regelgeving"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                            new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                            new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "Grondwet"),
                            new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 15.255177, typeof (float?))
                        }
            };
            const bool expected = true;

            //Act
            var actual = target.IsMatch(document);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsMatch" when invalid data.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void IsMatchWithInvalidDataTest()
        {
            //Arrange
            var target = new BusinessLayer.Search.Data.TopResult("Annotated");
            var document = new SolrDocument
            {
                Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "13745137"),
                            new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|020_Wet- en regelgeving"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                            new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                            new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "Grondwet"),
                            new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 15.255177, typeof (float?))
                        }
            };
            const bool expected = false;

            //Act
            var actual = target.IsMatch(document);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
