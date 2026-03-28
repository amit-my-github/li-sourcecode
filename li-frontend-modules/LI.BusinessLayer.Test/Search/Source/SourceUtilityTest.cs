using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source utility test class
    /// </summary>
    [TestClass]
    public class SourceUtilityTest : TestBase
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
        /// Scenario: Test method for "GetSourceTypes".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesTest()
        {
            //Arrange
            IEnumerable<string> values = new[] { "0|500_Naslagwerken", "1|200_Tijdschriften|250_AA" };

            //Act
            var actual = SourceUtility.GetSourceTypes(values);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("Naslagwerken", actual[0]);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceTypes" without level zero.
        /// Expectation: Result count should be zero. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesWithoutLevelZeroTest()
        {
            //Arrange
            IEnumerable<string> values = new[] { "1|200_Tijdschriften|250_AA" };

            //Act
            var actual = SourceUtility.GetSourceTypes(values);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceTypes" with null value.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetSourceTypesWithNullValueTest()
        {
            //Act
            var actual = SourceUtility.GetSourceTypes(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsSearchableSource" with null value.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsSearchableSourceWithNullTest()
        {
            //Act
            var actual = SourceUtility.IsSearchableSource(null);

            //Assert
            Assert.AreEqual(false, actual);
        }


        /// <summary>
        /// Scenario: Test method for "IsSearchableSource" with sources url.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsSearchableSourceTest()
        {
            //Arrange
            const string url = "/search?fq=Source_HF%3A1%7C500_Naslagwerken%7C250_Gemeentewet%20en%20haar%20toepassingen%20%28GMT%29";

            //Act
            var actual = SourceUtility.IsSearchableSource(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsSearchableSource" with external website url.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsSearchableSourceWithExternalWebsiteUrlTest()
        {
            //Arrange
            const string url = "https://hybrid.kluwer.nl/display?cip=hybrid&v=n&p=CSH-TOC-1402";

            //Act
            var actual = SourceUtility.IsSearchableSource(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsSingleDocumentSource" with null value.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsSingleDocumentSourceWithNullTest()
        {
            //Act
            var actual = SourceUtility.IsSingleDocumentSource(null);

            //Assert
            Assert.AreEqual(false, actual);
        }


        /// <summary>
        /// Scenario: Test method for "IsSingleDocumentSource" with sources url.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsSingleDocumentSourceTest()
        {
            //Arrange
            const string url = "/documents/12147772";

            //Act
            var actual = SourceUtility.IsSingleDocumentSource(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsSingleDocumentSource" with external website url.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsSingleDocumentSourceWithExternalWebsiteUrlTest()
        {
            //Arrange
            const string url = "https://hybrid.kluwer.nl/display?cip=hybrid&v=n&p=CSH-TOC-1402";

            //Act
            var actual = SourceUtility.IsSingleDocumentSource(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetHierarchyBreadcrumb" with null value.
        /// Expectation: Result should be Empty. 
        ///</summary>
        [TestMethod]
        public void GetHierarchyBreadcrumbEmptyTest()
        {
            //Act
            var actual = SourceUtility.GetHierarchyBreadcrumb(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetHierarchyBreadcrumb".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetHierarchyBreadcrumbTest()
        {
            //Arrange
            IEnumerable<string> values = new[] { "0|500_Naslagwerken", "1|500_Naslagwerken|250_Asser Serie", "2|500_Naslagwerken|250_Asser Serie|250_Asser (vmr) 3-VI* Zekerheidsrechten" };

            //Act
            var actual = SourceUtility.GetHierarchyBreadcrumb(values);

            //Assert
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("Naslagwerken", actual[0]);
            Assert.AreEqual("Asser Serie", actual[1]);
            Assert.AreEqual("Asser (vmr) 3-VI* Zekerheidsrechten", actual[2]);
        }

        /// <summary>
        /// Scenario: Test method for "IsDigibiebSource" with null value.
        /// Expectation: Result should be false. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IsDigibiebSourceWithNullTest()
        {
            //Act
            var actual = SourceUtility.IsDigibiebSource(null);

            //Assert
            Assert.AreEqual(false, actual);
        }


        /// <summary>
        /// Scenario: Test method for "IsDigibiebSource" with digibieb sources url.
        /// Expectation: Result should be true. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IsDigibiebSourceTest()
        {
            //Arrange
            const string url = "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013149432";

            //Act
            var actual = SourceUtility.IsDigibiebSource(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsDigibiebSource" with non digibieb source url.
        /// Expectation: Result should be false. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IsDigibiebSourceWithNonDigibiebUrlTest()
        {
            //Arrange
            const string url = "https://hybrid.kluwer.nl/display?cip=hybrid&v=n&p=CSH-TOC-1402";

            //Act
            var actual = SourceUtility.IsSingleDocumentSource(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        #endregion
    }
}
