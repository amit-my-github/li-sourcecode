using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Case number test class
    /// </summary>
    [TestClass]
    public class CaseNumberTest : TestBase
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
        /// Scenario: Test "Standardize" method with null
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeWithNullTest()
        {
            var expected = string.Empty;
            var actual = CaseNumber.Standardize(null);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase1Test()
        {
            const string caseNumber = "97/1572;21500";
            const string expected = "97/1572/21500";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase2Test()
        {
            const string caseNumber = "AWB97/1572";
            const string expected = "AWB97/1572";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase3Test()
        {
            const string caseNumber = "96/0016/090/199 A";
            const string expected = "96/16/90/199/A";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase4Test()
        {
            const string caseNumber = "183884";
            const string expected = "183884";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase5Test()
        {
            const string caseNumber = "6153 req.nr.";
            const string expected = "6153/REQ/NR";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase6Test()
        {
            const string caseNumber = "A 81/4";
            const string expected = "A/81/4";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase7Test()
        {
            const string caseNumber = " 6250/51 req.nr.";
            const string expected = "6250/51/REQ/NR";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase8Test()
        {
            const string caseNumber = "C-64/96";
            const string expected = "C/64/96";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase9Test()
        {
            const string caseNumber = "10.713";
            const string expected = "10/713";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase10Test()
        {
            const string caseNumber = "Zaak C-13/95";
            const string expected = "ZAAK/C/13/95";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase11Test()
        {
            const string caseNumber = "204448-VV-00-606";
            const string expected = "204448/VV/0/606";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Standardize" method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void StandardizeCase12Test()
        {
            const string caseNumber = "C0098/109HR";
            const string expected = "C98/109HR";
            var actual = CaseNumber.Standardize(caseNumber);
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
