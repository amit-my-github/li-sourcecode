using LI.Core.Security;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Test.Security
{
    /// <summary>
    /// Query string validator test class
    /// </summary>
    [TestClass]
    public class QueryStringValidatorTest : TestBase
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
        /// Scenario: Test GetChecksum method with null
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetChecksumNullTest()
        {
            //Act
            var actual = QueryStringValidator.GetChecksum(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test GetChecksum method
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetChecksumTest()
        {
            //Arrange
            var queryPairs = new Dictionary<string, string> { { "viewId", "4d8f5719-7c2f-4c2a-a008-8607881dd249" }};
            const string expected = "4a058e5d077f7bc1481fa4da7a09e7c77186f66f0d0817584aea10414ab5476b175506f4835e079fd07e888731c226c59e86031fe71dec6ac5d21603cb82378d";

            //Act
            var actual = QueryStringValidator.GetChecksum(queryPairs);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetChecksum method for order confirmation with success status
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetChecksumForOrderConfirmationWithSuccessStatusTest()
        {
            //Arrange
            var queryPairs = new Dictionary<string, string> { { "s", "Success" }, { "t", "bcb5f5db-ad75-47b0-8fd7-328105297da6" } };
            const string expected = "c5e4896f6212c67e847cef47dc7d209789d3e6c35507343d7167345ed894420de0c7e14c5e79a3e6fb103a8406552b773b0eb2c8ad4db9514a47bb3d07428dbd";

            //Act
            var actual = QueryStringValidator.GetChecksum(queryPairs);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetChecksum method for order confirmation with cancel status
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetChecksumForOrderConfirmationWithCancelStatusTest()
        {
            //Arrange
            var queryPairs = new Dictionary<string, string> { { "s", "Cancel" }, { "t", "bcb5f5db-ad75-47b0-8fd7-328105297da6" } };
            const string expected = "8de0fd559d450238865d189843bef9c5164025b5e6aac8bf48c283f231f9713f33a13ef3e8f2c5a66ca62dd0fe1f806a78e011bfa13ce240af27de152d820693";

            //Act
            var actual = QueryStringValidator.GetChecksum(queryPairs);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetChecksum method for order confirmation with fail status
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetChecksumForOrderConfirmationWithFailStatusTest()
        {
            //Arrange
            var queryPairs = new Dictionary<string, string> { { "s", "Fail" }, { "t", "bcb5f5db-ad75-47b0-8fd7-328105297da6" } };
            const string expected = "3536672980898f7cd7b2b996d042dbfcd2147fb78c6f3271dd067e94c997f09bd10278510aa124c19d550accbdff771ad772843b79f60d0cff54d646f061dff4";

            //Act
            var actual = QueryStringValidator.GetChecksum(queryPairs);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method
        /// Expectation: Result should return true.
        /// </summary>
        [TestMethod]
        public void IsValidTest()
        {
            //Arrange
            const string checksum = "4D09AC8323EA9CBD47C70580E4B7A3C26AD695BC";
            var queryPairs = new Dictionary<string, string> { { "id", "234" }, { "Url", "https://test.legalintelligence.com/FrontEnd/Doc.aspx?docid=9015520&doctype=reg&alertid=892" } };
            const bool expected = true;

            //Act
            var actual = QueryStringValidator.IsValid(checksum, queryPairs);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method with Invalid data
        /// Expectation: Result should return false.
        /// </summary>
        [TestMethod]
        public void IsValidWithInvalidDataTest()
        {
            //Arrange
            const string checksum = "88569C8323EA9CBD47C70580E4B7A3C26AD695KL";
            var queryPairs = new Dictionary<string, string> { { "id", "234" }, { "Url", "https://test.legalintelligence.com/FrontEnd/Doc.aspx?docid=9015520&doctype=reg&alertid=892" } };
            const bool expected = false;

            //Act
            var actual = QueryStringValidator.IsValid(checksum, queryPairs);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method with changed order
        /// Expectation: Result should return true.
        /// </summary>
        [TestMethod]
        public void IsValidWithChangedOrderTest()
        {
            //Arrange
            var queryPairs = new Dictionary<string, string> { { "source", "AB" }, { "docid", "234" }, { "Url", "https://test.legalintelligence.com/FrontEnd/Doc.aspx?docid=9015520&doctype=reg&alertid=892" } };
            const bool expected = true;

            //Act
            var checksum = QueryStringValidator.GetChecksum(queryPairs);
            var queryPairsOrdered = queryPairs.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
            var actual = QueryStringValidator.IsValid(checksum, queryPairsOrdered);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetQueryStringWithChecksum method
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetQueryStringWithChecksumTest()
        {
            //Arrange
            var queryPairs = new Dictionary<string, string> { { "source", "AB" }, { "docid", "234" }, { "Url", "https://test.legalintelligence.com/FrontEnd/Doc.aspx?docid=9015520&doctype=reg&alertid=892" } };
            const string expected = "docid=234&source=AB&Url=https%3a%2f%2ftest.legalintelligence.com%2fFrontEnd%2fDoc.aspx%3fdocid%3d9015520%26doctype%3dreg%26alertid%3d892&qkey=7c4128aa4f902d5691ead57076cd6bea423cdd3d594e98575314c4e9557ba9a6f1e1c6ef64d0037545f4f553985382f2cb5b7ee0e8e497ec1545357118f21147";
            
            //Act
            var actual = QueryStringValidator.GetQueryStringWithChecksum(queryPairs);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetQueryStringWithChecksum method for order confirmation
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetQueryStringWithChecksumForOrderConfirmationTest()
        {
            //Arrange
            var queryPairs = new Dictionary<string, string> {{"s", "Success"}, {"t", "bcb5f5db-ad75-47b0-8fd7-328105297da6"}};
            const string expected = "s=Success&t=bcb5f5db-ad75-47b0-8fd7-328105297da6&qkey=c5e4896f6212c67e847cef47dc7d209789d3e6c35507343d7167345ed894420de0c7e14c5e79a3e6fb103a8406552b773b0eb2c8ad4db9514a47bb3d07428dbd";

            //Act
            var actual = QueryStringValidator.GetQueryStringWithChecksum(queryPairs);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetQueryStringWithChecksum method
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetQueryStringWithChecksumForSpecialFeatureTest()
        {
            //Arrange
            var queryPairs = new Dictionary<string, string> { { "Url", "https://google.com/doc/India?artikel=I" } };
            const string expected = "Url=https%3a%2f%2fgoogle.com%2fdoc%2fIndia%3fartikel%3dI&usc=d42d493f036f6d061395b1d41beffd3823af27a6e76a184f34005cde241da4c7c53107d78736244f6f9c3538c46b8a7dc7c4f3f548a53f23a0860c20e4d25c39";

            //Act
            var actual = QueryStringValidator.GetQueryStringWithChecksum(queryPairs, "usc");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetQueryStringWithChecksum method with null
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetQueryStringWithChecksumNullTest()
        {
            //Act
            var actual = QueryStringValidator.GetQueryStringWithChecksum(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        #endregion
    }
}
