using LI.AlertsSender.Email;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.AlertsSender.Test.Email
{
    /// <summary>
    /// Email header test class
    /// </summary>
    [TestClass]
    public class EmailHeaderTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private EmailHeader _target;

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
            _target = new EmailHeader();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for verifying a Construct Header for basic  search. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [TestMethod]
        public void ConstructHeaderForBasicSearchTest()
        {
            //Arrange
            const string expectedHtml = "<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td valign=\"top\" height=\"20\" style=\"height:20px;font-size:0;line-height:0\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" width=\"1\" height=\"20\" alt=\"\" border=\"0\" style=\"display:block\"></td></tr><tr><td valign=\"top\" width=\"17%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">Alert:</td><td valign=\"top\" width=\"5%\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td><td valign=\"top\" width=\"78%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left;font-weight:bold\">Alert-20122014-MVC-1</td></tr><tr><td valign=\"top\" height=\"20px\" style=\"font-size:0px;line-height:0px\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td></tr><tr><td valign=\"top\" width=\"17%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">Searched for:</td><td valign=\"top\" width=\"5%\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td><td valign=\"top\" width=\"78%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left;font-weight:bold\">recht</td></tr><tr><td valign=\"top\" height=\"20px\" style=\"font-size:0px;line-height:0px\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td></tr></table>";

            //Act
            var actualHtml = _target.ConstructHeader(Common.TestData.BasicSearchInfo, new DateTime(2015, 01, 05), string.Empty, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(expectedHtml, actualHtml);
        }

        /// <summary>
        /// Scenario: Test method for verifying a Construct Header for comprehensive  search. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [TestMethod]
        public void ConstructHeaderForComprehensiveSearchTest()
        {
            //Arrange
            const string expectedHtml = "<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td valign=\"top\" height=\"20\" style=\"height:20px;font-size:0;line-height:0\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" width=\"1\" height=\"20\" alt=\"\" border=\"0\" style=\"display:block\"></td></tr><tr><td valign=\"top\" width=\"17%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">Alert:</td><td valign=\"top\" width=\"5%\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td><td valign=\"top\" width=\"78%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left;font-weight:bold\">Alert-MVC-CS-SR-3</td></tr><tr><td valign=\"top\" height=\"20px\" style=\"font-size:0px;line-height:0px\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td></tr><tr><td valign=\"top\" width=\"17%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">Searched in title:</td><td valign=\"top\" width=\"5%\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td><td valign=\"top\" width=\"78%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left;font-weight:bold\">Recht</td></tr><tr><td valign=\"top\" height=\"20px\" style=\"font-size:0px;line-height:0px\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td></tr><tr><td valign=\"top\" width=\"17%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">Without the words:</td><td valign=\"top\" width=\"5%\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td><td valign=\"top\" width=\"78%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left;font-weight:bold\">india</td></tr><tr><td valign=\"top\" height=\"20px\" style=\"font-size:0px;line-height:0px\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td></tr><tr><td valign=\"top\" width=\"17%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">Author surname:</td><td valign=\"top\" width=\"5%\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td><td valign=\"top\" width=\"78%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left;font-weight:bold\">author</td></tr><tr><td valign=\"top\" height=\"20px\" style=\"font-size:0px;line-height:0px\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td></tr><tr><td valign=\"top\" width=\"17%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">Searched for:</td><td valign=\"top\" width=\"5%\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td><td valign=\"top\" width=\"78%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left;font-weight:bold\">Recht</td></tr><tr><td valign=\"top\" height=\"20px\" style=\"font-size:0px;line-height:0px\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td></tr></table>";

            //Act
            var actualHtml = _target.ConstructHeader(Common.TestData.ComprehensiveSearchInfo, new DateTime(2015, 01, 05), string.Empty, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(expectedHtml, actualHtml);
        }
        
        /// <summary>
        /// Scenario: Test method for verifying a Construct Header for source search. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [TestMethod]
        public void ConstructHeaderForSourceTest()
        {
            //Arrange
            const string expectedHtml = "<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td valign=\"top\" height=\"20\" style=\"height:20px;font-size:0;line-height:0\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" width=\"1\" height=\"20\" alt=\"\" border=\"0\" style=\"display:block\"></td></tr><tr><td valign=\"top\" width=\"17%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">Alert:</td><td valign=\"top\" width=\"5%\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td><td valign=\"top\" width=\"78%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left;font-weight:bold\">alert pb multiple source<br>Document added to 05.01.2015</td></tr><tr><td valign=\"top\" height=\"20px\" style=\"font-size:0px;line-height:0px\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td></tr></table>";

            //Act
            var actualHtml = _target.ConstructHeader(Common.TestData.SourceInfo, new DateTime(2015, 01, 05), string.Empty, false, CultureCode.EnglishUnitedStates);

            //Assert
            Assert.AreEqual(expectedHtml, actualHtml);
        }

        /// <summary>
        /// Scenario: Test method for verifying a Construct Header for coreent content search. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [TestMethod]
        public void ConstructHeaderForCurrentContentTest()
        {
            //Arrange
            const string expectedHtml = "<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td valign=\"top\" height=\"20\" style=\"height:20px;font-size:0;line-height:0\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" width=\"1\" height=\"20\" alt=\"\" border=\"0\" style=\"display:block\"></td></tr><tr><td valign=\"top\" width=\"17%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left\">Alert:</td><td valign=\"top\" width=\"5%\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td><td valign=\"top\" width=\"78%\" style=\"font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:16px;color:#333333;text-align:left;font-weight:bold\">Alert-CurrentContent</td></tr><tr><td valign=\"top\" height=\"20px\" style=\"font-size:0px;line-height:0px\"><img src=\"https://localhost/LIWeb/Content/Images/spacer.gif\" align=\"top\" alt=\"\" border=\"0\" width=\"20\" height=\"1\" style=\"display:block\"></td></tr></table>";

            //Act
            var actualHtml = _target.ConstructHeader(Common.TestData.CurrentContentInfo, new DateTime(2015, 01, 05), string.Empty, false, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(expectedHtml, actualHtml);
        }

        #endregion
    }
}
