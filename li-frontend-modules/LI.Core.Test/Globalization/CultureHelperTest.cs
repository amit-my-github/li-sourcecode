using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Test.Globalization
{
    /// <summary>
    /// Culture helper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class CultureHelperTest : TestBase
    {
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
        /// Scenario: Test IsValidCultureCode method with valid code.
        /// Expectation: Result should be true 
        /// </summary>
        [TestMethod]
        public void IsValidCultureCodeTest()
        {
            //Arrange
            const string code = CultureCode.DutchNetherlands;

            //Act
            var actual = CultureHelper.IsValidCultureCode(code);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsValidCultureCode method with invalid code.
        /// Expectation: Result should be false 
        /// </summary>
        [TestMethod]
        public void IsValidCultureCodeWithInvalidCodeTest()
        {
            //Arrange
            const string code = "nl";

            //Act
            var actual = CultureHelper.IsValidCultureCode(code);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test GetTwoLetterISOLanguageName method.
        /// Expectation: Result should be "en" 
        /// </summary>
        [TestMethod]
        public void GetTwoLetterIsoLanguageNameTest()
        {
            //Arrange
            const string code = CultureCode.EnglishUnitedStates;

            //Act
            var actual = CultureHelper.GetTwoLetterIsoLanguageName(code);

            //Assert
            Assert.AreEqual("en", actual);
        }

        /// <summary>
        /// Scenario: Test number format method.
        /// Expectation: Result should be "5,000" 
        /// </summary>
        [TestMethod]
        public void FormatNumberTest()
        {
            //Arrange
            const int number = 5000;

            //Act
            var actual = CultureHelper.FormatNumber(CultureCode.EnglishUnitedStates, number);

            //Assert
            Assert.AreEqual("5,000", actual);
        }

        /// <summary>
        /// Scenario: Test number format method with number of decimal places to use in numeric values.
        /// Expectation: Result should be "5,000.0000" 
        /// </summary>
        [TestMethod]
        public void FormatNumberWithPrecisionTest()
        {
            //Arrange
            const int number = 5000;

            //Act
            var actual = CultureHelper.FormatNumber(CultureCode.EnglishUnitedStates, number, 4);

            //Assert
            Assert.AreEqual("5,000.0000", actual);
        }

        /// <summary>
        /// Scenario: Test GetShortDate with nl-NL culture.
        /// Expectation: Result should be 23-06-2020 
        /// </summary>
        [TestMethod]
        public void GetShortDateWithNLCultureTest()
        {
            //Arrange
            var date = new DateTime(2020,06,23,14,25,13);

            //Act
            var actual = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, date);

            //Assert
            Assert.AreEqual("23-6-2020", actual);
        }

        /// <summary>
        /// Scenario: Test GetShortDate with en-US culture.
        /// Expectation: Result should be 06/23/2020 
        /// </summary>
        [TestMethod]
        public void GetShortDateWithUsCultureTest()
        {
            //Arrange
            var date = new DateTime(2020, 06, 23, 14, 25, 13);

            //Act
            var actual = CultureHelper.GetShortDate(CultureCode.EnglishUnitedStates, date);

            //Assert
            Assert.AreEqual("6/23/2020", actual);
        }

        /// <summary>
        /// Scenario: Test GetShortDateTime with nl-NL culture.
        /// Expectation: Result should be 23-06-2020 14:25
        /// </summary>
        [TestMethod]
        public void GetShortDateTimeWithNLCultureTest()
        {
            //Arrange
            var date = new DateTime(2020, 06, 23, 14, 25, 13);

            //Act
            var actual = CultureHelper.GetShortDateTime(CultureCode.DutchNetherlands, date);

            //Assert
            Assert.AreEqual("23-6-2020 14:25", actual);
        }

        /// <summary>
        /// Scenario: Test GetShortDateTime with en-US culture.
        /// Expectation: Result should be 06/23/2020 14:25
        /// </summary>
        [TestMethod]
        public void GetShortDateTimeWithUsCultureTest()
        {
            //Arrange
            var date = new DateTime(2020, 06, 23, 14, 25, 13);

            //Act
            var actual = CultureHelper.GetShortDateTime(CultureCode.EnglishUnitedStates, date);

            //Assert
            Assert.AreEqual("6/23/2020 2:25 PM", actual);
        }

        /// <summary>
        /// Scenario: Test GetLongDateTime with nl-NL culture.
        /// Expectation: Result should be 23-06-2020 14:25:13
        /// </summary>
        [TestMethod]
        public void GetLongDateTimeWithNLCultureTest()
        {
            //Arrange
            var date = new DateTime(2020, 06, 23, 14, 25, 13);

            //Act
            var actual = CultureHelper.GetLongDateTime(CultureCode.DutchNetherlands, date);

            //Assert
            Assert.AreEqual("23-6-2020 14:25:13", actual);
        }

        /// <summary>
        /// Scenario: Test GetLongDateTime with en-US culture.
        /// Expectation: Result should be 06/23/2020 14:25:13
        /// </summary>
        [TestMethod]
        public void GetLongDateTimeWithUsCultureTest()
        {
            //Arrange
            var date = new DateTime(2020, 06, 23, 14, 25, 13);

            //Act
            var actual = CultureHelper.GetLongDateTime(CultureCode.EnglishUnitedStates, date);

            //Assert
            Assert.AreEqual("6/23/2020 2:25:13 PM", actual);
        }

        /// <summary>
        /// Scenario: Test GetAbbreviatedDayNames with en-US culture.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetAbbreviatedDayNamesWithUsCultureTest()
        {
            //Act
            var actual = CultureHelper.GetAbbreviatedDayNames(CultureCode.EnglishUnitedStates);

            //Assert
            Assert.AreEqual(7, actual.Count);
            Assert.AreEqual("Sun", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test GetAbbreviatedDayNames with nl-NL culture.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetAbbreviatedDayNamesWithNLCultureTest()
        {
            //Act
            var actual = CultureHelper.GetAbbreviatedDayNames(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(7, actual.Count);
            Assert.AreEqual("zo", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test is verifying currency symbol.
        /// Expectation: Currency should be euro.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "EuroCurrency")]
        [TestMethod]
        public void GetEuroCurrencyTest()
        {
            //Arrange
            const string expected = "€";

            //Act
            var actual = CultureHelper.GetCurrencySymbol(CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "FormatNumber" with decimal.
        /// Expectation: Expected result should be 180,00.
        /// </summary>
        [TestMethod]
        public void FormatNumberWithDecimalTest()
        {
            //Arrange
            const string expected = "180,00";

            //Act
            var actual = CultureHelper.FormatNumber(CultureCode.DutchNetherlands, 180.00M);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "FormatNumber" with decimal and 3 precision.
        /// Expectation: Expected result should be 180,000.
        /// </summary>
        [TestMethod]
        public void FormatNumberForDecimalWithPrecisionTest()
        {
            //Arrange
            const string expected = "180,000";

            //Act
            var actual = CultureHelper.FormatNumber(CultureCode.DutchNetherlands, 180, 3);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }


        /// <summary>
        /// Scenario: Test is verifying currency symbol.
        /// Expectation: Currency should be dollar.
        /// </summary>
        [TestMethod]
        public void GetDollarCurrencyTest()
        {
            //Arrange
            const string expected = "$";

            //Act
            var actual = CultureHelper.GetCurrencySymbol(CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "FormatNumber" method with float.
        /// Expectation: Expected result should be 180,12.
        /// </summary>
        [TestMethod]
        public void FormatNumberWithFloatTest()
        {
            //Arrange
            const string expected = "180,12";

            //Act
            var actual = CultureHelper.FormatNumber(CultureCode.DutchNetherlands, 180.123F);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetMonthNames" method
        /// Expectation: Result should be expected.
        /// </summary>
        [TestMethod]
        public void GetMonthNamesTest()
        {
            //Arrange
            var monthNumbers = new List<short> { 1 };
            var expectedMonthName = "January";

            //Act
            var actual = CultureHelper.GetMonthNames(CultureCode.EnglishUnitedStates, monthNumbers);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedMonthName, actual[1]);
        }

        #endregion
    }
}
