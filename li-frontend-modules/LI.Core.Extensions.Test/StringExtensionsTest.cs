using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// String extensions test class
    /// </summary>
    [TestClass]
    public class StringExtensionsTest : TestBase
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
        /// Scenario: Test "IsNumeric" method with numeric data
        /// Expectation: Method should return true
        ///</summary>
        [TestMethod]
        public void IsNumericTest()
        {
            //Arrange 
            const string value = "895363";

            //Act
            var actual = value.IsNumeric();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "IsNumeric" method with null
        /// Expectation: Method should return false
        ///</summary>
        [TestMethod]
        public void IsNumericNullTest()
        {
            //Arrange 
            const string value = null;

            //Act
            var actual = value.IsNumeric();

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsNumeric" method with not digit
        /// Expectation: Method should return false
        ///</summary>
        [TestMethod]
        public void IsNumericWithNonDigitTest()
        {
            //Arrange 
            const string value = "56ghdghdg";

            //Act
            var actual = value.IsNumeric();

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsNumeric" method with empty string
        /// Expectation: Method should return false
        ///</summary>
        [TestMethod]
        public void IsNumericEmptyStringTest()
        {
            //Arrange 
            var value = string.Empty;

            //Act
            var actual = value.IsNumeric();

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsNumeric" method with double data
        /// Expectation: Method should return true
        ///</summary>
        [TestMethod]
        public void IsNumericWithDoubleTest()
        {
            //Arrange 
            const string value = "89.5363";

            //Act
            var actual = value.IsNumeric();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "IsNumeric" method with negative data
        /// Expectation: Method should return true
        ///</summary>
        [TestMethod]
        public void IsNumericWithNegativeTest()
        {
            //Arrange 
            const string value = "-89.53";

            //Act
            var actual = value.IsNumeric();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "ToSeparateString" method with null
        /// Expectation: Method should return string.empty
        /// </summary>
        [TestMethod]
        public void ToSeparateStringNullTest()
        {
            //Arrange
            string[] value = GetNull();
            const string separater = ",";
            var expected = string.Empty;

            //Act
            var actual = value.ToSeparateString(separater);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToSeparateString" method with null separator
        /// Expectation: Method should return string.empty
        /// </summary>
        [TestMethod]
        public void ToSeparateStringWithNullSeparatorTest()
        {
            //Arrange
            var value = new[] { "A", "B", "C" };
            const string separator = null;
            const string expected = "ABC";

            //Act
            var actual = value.ToSeparateString(separator);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToSeparateString" method
        /// Expectation: Method should return string.empty
        /// </summary>
        [TestMethod]
        public void ToSeparateStringTest()
        {
            //Arrange
            var value = new[] { "A", "B", "C", "", "D", null, "E" };
            const string separator = ",";
            const string expected = "A,B,C,D,E";

            //Act
            var actual = value.ToSeparateString(separator);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToList" method with null
        /// Expectation: Method should return empty list
        /// </summary>
        [TestMethod]
        public void ToListNullTest()
        {
            //Arrange
            var value = GetNullString();
            const string separater = ",";

            //Act
            var actual = value.ToList(separater);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "ToUniqueList" method with null
        /// Expectation: Method should return empty list
        /// </summary>
        [TestMethod]
        public void ToUniqueListNullTest()
        {
            //Arrange
            var value = GetNullString();
            const string separater = ",";

            //Act
            var actual = value.ToUniqueList(separater);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "ToList" method
        /// Expectation: Test method should return 6 item
        /// </summary>
        [TestMethod]
        public void ToListTest()
        {
            //Arrange
            const string value = "A|B||C |    |D|A|E";
            const string separater = "|";

            //Act
            var actual = value.ToList(separater);

            //Assert
            Assert.AreEqual(6, actual.Count);
            Assert.AreEqual("A", actual[0]);
            Assert.AreEqual("B", actual[1]);
            Assert.AreEqual("C", actual[2]);
            Assert.AreEqual("D", actual[3]);
            Assert.AreEqual("A", actual[4]);
            Assert.AreEqual("E", actual[5]);
        }

        /// <summary>
        /// Scenario: Test "ToUniqueList" method
        /// Expectation: Test method should return 5 item
        /// </summary>
        [TestMethod]
        public void ToUniqueListTest()
        {
            //Arrange
            const string value = "A|B||C |    |D|A|E";
            const string separater = "|";

            //Act
            var actual = value.ToUniqueList(separater);

            //Assert
            Assert.AreEqual(5, actual.Count);
            Assert.AreEqual("A", actual[0]);
            Assert.AreEqual("B", actual[1]);
            Assert.AreEqual("C", actual[2]);
            Assert.AreEqual("D", actual[3]);
            Assert.AreEqual("E", actual[4]);
        }

        /// <summary>
        /// Scenario: Test "ToList" method with null
        /// Expectation: Method should return empty list
        /// </summary>
        [TestMethod]
        public void ToListGenericVersionNullTest()
        {
            //Arrange
            var value = GetNullString();
            const string separater = ",";

            //Act
            var actual = value.ToList<int>(separater);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "ToUniqueList" method with null
        /// Expectation: Method should return empty list
        /// </summary>
        [TestMethod]
        public void ToUniqueListGenericVersionNullTest()
        {
            //Arrange
            var value = GetNullString();
            const string separater = ",";

            //Act
            var actual = value.ToUniqueList<int>(separater);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "ToList" method with int
        /// Expectation: Test method should return 4 item
        /// </summary>
        [TestMethod]
        public void ToListGenericVersionIntTest()
        {
            //Arrange
            const string value = "4,5,,6, ,-9";
            const string separater = ",";

            //Act
            var actual = value.ToList<int>(separater);

            //Assert
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual(4, actual[0]);
            Assert.AreEqual(5, actual[1]);
            Assert.AreEqual(6, actual[2]);
            Assert.AreEqual(-9, actual[3]);
        }

        /// <summary>
        /// Scenario: Test "ToList" method with int
        /// Expectation: Test method should return 4 item
        /// </summary>
        [TestMethod]
        public void ToUniqueGenericVersionIntTest()
        {
            //Arrange
            const string value = "4,5,,6, ,-9,4,6";
            const string separater = ",";

            //Act
            var actual = value.ToUniqueList<int>(separater);

            //Assert
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual(4, actual[0]);
            Assert.AreEqual(5, actual[1]);
            Assert.AreEqual(6, actual[2]);
            Assert.AreEqual(-9, actual[3]);
        }

        /// <summary>
        /// Scenario: Test "ToList" method with long
        /// Expectation: Test method should return 4 item
        /// </summary>
        [TestMethod]
        public void ToListGenericVersionLongTest()
        {
            //Arrange
            const string value = "41,51,,61, ,-91";
            const string separater = ",";

            //Act
            var actual = value.ToList<long>(separater);

            //Assert
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual(41, actual[0]);
            Assert.AreEqual(51, actual[1]);
            Assert.AreEqual(61, actual[2]);
            Assert.AreEqual(-91, actual[3]);
        }

        /// <summary>
        /// Scenario: Test "ToList" method with double
        /// Expectation: Test method should return 4 item
        /// </summary>
        [TestMethod]
        public void ToUniqueGenericVersionDoubleTest()
        {
            //Arrange
            const string value = "4.1,5.34,6.67, ,-9.32,4.1,6.67";
            const string separater = ",";

            //Act
            var actual = value.ToUniqueList<double>(separater);

            //Assert
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual(4.1, actual[0]);
            Assert.AreEqual(5.34, actual[1]);
            Assert.AreEqual(6.67, actual[2]);
            Assert.AreEqual(-9.32, actual[3]);
        }

        /// <summary>
        /// Scenario: Test "ToList" method with invalid type
        /// Expectation: Test method should return 4 item
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(NotSupportedException))]
        public void ToUniqueGenericVersionInvalidTypeTest()
        {
            //Arrange
            const string value = "4.1,5.34,6.67, ,-9.32,4.1,6.67";
            const string separater = ",";

            //Act
            value.ToUniqueList<bool>(separater);
        }

        /// <summary>
        /// Scenario: Test "ToHtmlEncode" method with empty string
        /// Expectation: Test method should return string.empty
        /// </summary>
        [TestMethod]
        public void ToHtmlEncodeWithEmptyStringTest()
        {
            //Arrange
            var value = string.Empty;
            var expected = string.Empty;

            //Act
            var actual = value.ToHtmlEncode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToHtmlEncode" method with null
        /// Expectation: Test method should return null
        /// </summary>
        [TestMethod]
        public void ToHtmlEncodeWithNullTest()
        {
            //Arrange
            var value = GetNullString();
            var expected = GetNullString();

            //Act
            var actual = value.ToHtmlEncode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToHtmlEncode" method with string
        /// Expectation: Test method should return encode string
        /// </summary>
        [TestMethod]
        public void ToHtmlEncodeTest()
        {
            //Arrange
            const string value = "<Ecode>&<Decode>";
            const string expected = "&lt;Ecode&gt;&amp;&lt;Decode&gt;";

            //Act
            var actual = value.ToHtmlEncode();

            //Assert
            Assert.AreEqual(expected, actual);
        }


        /// <summary>
        /// Scenario: Test "ToHtmlEncode" method with string
        /// Expectation: Test method should return encode string
        /// </summary>
        [TestMethod]
        public void ToHtmlEncodeWithEuroSignTest()
        {
            //Arrange
            const string value = "€";
            const string expected = "&euro;";

            //Act
            var actual = value.ToHtmlEncode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToHtmlDecode" method with empty string
        /// Expectation: Test method should return string.empty
        /// </summary>
        [TestMethod]
        public void ToHtmlDecodeWithEmptyStringTest()
        {
            //Arrange
            var value = string.Empty;
            var expected = string.Empty;

            //Act
            var actual = value.ToHtmlDecode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToHtmlDecode" method with null
        /// Expectation: Test method should return null
        /// </summary>
        [TestMethod]
        public void ToHtmlDecodeWithNullTest()
        {
            //Arrange
            var value = GetNullString();
            var expected = GetNullString();

            //Act
            var actual = value.ToHtmlDecode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToHtmlDecode" method with string
        /// Expectation: Test method should return encode string
        /// </summary>
        [TestMethod]
        public void ToHtmlDecodeTest()
        {
            //Arrange
            const string value = "&lt;Ecode&gt;&amp;&lt;Decode&gt;";
            const string expected = "<Ecode>&<Decode>";

            //Act
            var actual = value.ToHtmlDecode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToUrlEncode" method with empty string
        /// Expectation: Test method should return string.empty
        /// </summary>
        [TestMethod]
        public void ToUrlEncodeWithEmptyStringTest()
        {
            //Arrange
            var value = string.Empty;
            var expected = string.Empty;

            //Act
            var actual = value.ToUrlEncode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToUrlEncode" method with null
        /// Expectation: Test method should return null
        /// </summary>
        [TestMethod]
        public void ToUrlEncodeWithNullTest()
        {
            //Arrange
            var value = GetNullString();
            var expected = GetNullString();

            //Act
            var actual = value.ToUrlEncode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToUrlEncode" method with string
        /// Expectation: Test method should return encoded string
        /// </summary>
        [TestMethod]
        public void ToUrlEncodeTest()
        {
            //Arrange
            const string value = "\"This is url & encoding/decoding\"";
            const string expected = "%22This+is+url+%26+encoding%2fdecoding%22";

            //Act
            var actual = value.ToUrlEncode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToUrlEncode" method with utf-8 encoding
        /// Expectation: Test method should return encoded string
        /// </summary>
        [TestMethod]
        public void ToUrlEncodeWithUtf8EncodingTest()
        {
            //Arrange
            const string value = "\"This is url & encoding/decoding\"";
            const string expected = "%22This+is+url+%26+encoding%2fdecoding%22";

            //Act
            var actual = value.ToUrlEncode(Encoding.UTF8);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToUrlEncode" method with ASCII encoding
        /// Expectation: Test method should return encoded string
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ASCII")]
        [TestMethod]
        // ReSharper disable once InconsistentNaming
        public void ToUrlEncodeWithASCIIEncodingTest()
        {
            //Arrange
            const string value = "\"This is url & encoding/decoding\"";
            const string expected = "%22This+is+url+%26+encoding%2fdecoding%22";

            //Act
            var actual = value.ToUrlEncode(Encoding.ASCII);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToUrlDecode" method with empty string
        /// Expectation: Test method should return string.empty
        /// </summary>
        [TestMethod]
        public void ToUrlDecodeWithEmptyStringTest()
        {
            //Arrange
            var value = string.Empty;
            var expected = string.Empty;

            //Act
            var actual = value.ToUrlDecode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToUrlDecode" method with null
        /// Expectation: Test method should return null
        /// </summary>
        [TestMethod]
        public void ToUrlDecodeWithNullTest()
        {
            //Arrange
            var value = GetNullString();
            var expected = GetNullString();

            //Act
            var actual = value.ToUrlDecode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToUrlDecode" method with string
        /// Expectation: Test method should return encode string
        /// </summary>
        [TestMethod]
        public void ToUrlDecodeTest()
        {
            //Arrange
            const string value = "%22This+is+url+%26+encoding%2fdecoding%22";
            const string expected = "\"This is url & encoding/decoding\"";

            //Act
            var actual = value.ToUrlDecode();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "EscapeRegexChars" method with null
        /// Expectation: Method should return null
        /// </summary>
        [TestMethod]
        public void EscapeRegexCharsNullTest()
        {
            //Arrange
            var value = GetNullString();
            var expected = GetNullString();

            //Act
            var actual = value.EscapeRegexChars();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "EscapeRegexChars" method
        /// Expectation: Method should escape regex chars
        /// </summary>
        [TestMethod]
        public void EscapeRegexCharsTest()
        {
            //Arrange
            const string value = "Test^Test$Test.Test(a){b}Test-Test\\Test#Test+Test[Test]?";
            const string expected = "Test\\^Test\\$Test\\.Test\\(a\\)\\{b\\}Test\\-Test\\\\Test\\#Test\\+Test\\[Test\\]\\?";

            //Act
            var actual = value.EscapeRegexChars();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToBoolean" method with empty test
        /// Expectation: Method should be false
        /// </summary>
        [TestMethod]
        public void ToBooleanWithEmptyStringTest()
        {
            //Arrange
            var value = string.Empty;
            const bool expected = false;

            //Act
            var actual = value.ToBoolean();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToBoolean" method with true
        /// Expectation: Method should be true
        /// </summary>
        [TestMethod]
        public void ToBooleanTest()
        {
            //Arrange
            const string value = "true";
            const bool expected = true;

            //Act
            var actual = value.ToBoolean();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToBoolean" method with 1
        /// Expectation: Method should be true
        /// </summary>
        [TestMethod]
        public void ToBooleanWithOneTest()
        {
            //Arrange
            const string value = "1";
            const bool expected = true;

            //Act
            var actual = value.ToBoolean();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToSafeSqlString" method with null
        /// Expectation: Method should be bull
        /// </summary>
        [TestMethod]
        public void ToSafeSqlStringNullTest()
        {
            //Arrange
            var value = GetNullString();
            var expected = GetNullString();

            //Act
            var actual = value.ToSafeSqlString();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ToSafeSqlString" method
        /// Expectation: Method should return safe sql string
        /// </summary>
        [TestMethod]
        public void ToSafeSqlStringTest()
        {
            //Arrange
            const string value = "string's test";
            const string expected = "string''s test";

            //Act
            var actual = value.ToSafeSqlString();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "EscapeSqlLikeWildcardCharacter" method with null
        /// Expectation: Method should be bull
        /// </summary>
        [TestMethod]
        public void EscapeSqlLikeWildcardCharacterNullTest()
        {
            //Arrange
            var value = GetNullString();
            var expected = GetNullString();

            //Act
            var actual = value.EscapeSqlLikeWildcardCharacter();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "EscapeSqlLikeWildcardCharacter" method
        /// Expectation: Method should return safe sql string
        /// </summary>
        [TestMethod]
        public void EscapeSqlLikeWildcardCharacterTest()
        {
            //Arrange
            const string value = "XTest [REG_1][SSO] %2";
            const string expected = "XTest [[]REG[_]1][[]SSO] [%]2";

            //Act
            var actual = value.EscapeSqlLikeWildcardCharacter();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "RemoveHtml" method with empty text
        /// Expectation: Method should return empty text
        /// </summary>
        [TestMethod]
        public void RemoveHtmlWithEmptyTextTest()
        {
            //Arrange
            var value = string.Empty;
            var expected = string.Empty;

            //Act
            var actual = value.RemoveHtml();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "RemoveHtml" method
        /// Expectation: Method should return plain text
        /// </summary>
        [TestMethod]
        public void RemoveHtmlTest()
        {
            //Arrange
            var value = "<br><style type=text/css>.s{width:100%;}</style><b>&quot;Inner&nbsp;Text&quot;<\\b><i>" + Environment.NewLine + Environment.NewLine + "</i><div><span>ok</span></div>";
            const string expected = "\"Inner Text\" ok";

            //Act
            var actual = value.RemoveHtml();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "RemoveNewLine" method
        /// Expectation: Method should return text without newline
        /// </summary>
        [TestMethod]
        public void RemoveNewLineTest()
        {
            //Arrange
            var value = "This is legal \r\nintelligence." + Environment.NewLine + " This is tesing.";
            const string expectedValue = "This is legal intelligence. This is tesing.";

            //Act
            var actualValue = value.RemoveNewLine();

            //Assert
            Assert.AreEqual(expectedValue, actualValue);
        }

        /// <summary>
        /// Scenario: Test "RemoveNewLine" method
        /// Expectation: Method should return text without newline
        /// </summary>
        [TestMethod]
        public void ReplaceNewLineTest()
        {
            //Arrange
            var value = "This is legal\r\nintelligence." + Environment.NewLine + "This is tesing.";
            const string replaceText = " ";
            const string expectedValue = "This is legal intelligence. This is tesing.";

            //Act
            var actualValue = value.ReplaceNewLine(replaceText);

            //Assert
            Assert.AreEqual(expectedValue, actualValue);
        }

        /// <summary>
        /// Scenario: Test "RemoveNewLine" method with null
        /// Expectation: Method should return empty string
        /// </summary>
        [TestMethod]
        public void ReplaceNewLineWithNullTest()
        {
            //Arrange
            var value = GetNullString();
            const string replaceText = " ";
            var expected = string.Empty;

            //Act
            var actualValue = value.ReplaceNewLine(replaceText);

            //Assert
            Assert.AreEqual(expected, actualValue);
        }

        /// <summary>
        /// Scenario: Test "ReplaceAll" method
        /// Expectation: Method should return text without specified characters.
        /// </summary>
        [TestMethod]
        public void ReplaceAllTest()
        {
            //Arrange
            const string value = "Abc / xyz / pqr;s, e:f \\ g";
            const string expected = "Abcxyzpqrsefg";

            //Act
            var actualValue = value.ReplaceAll(new[] { " ", ",", "/", "\\", ";", ":" }, "");

            //Assert
            Assert.AreEqual(expected, actualValue);
        }

        /// <summary>
        /// Scenario: Test "ReplaceAll" method with null
        /// Expectation: Method should return null.
        /// </summary>
        [TestMethod]
        public void ReplaceAllWithNullTest()
        {
            //Arrange
            const string value = null;
            const string expected = null;

            //Act
            var actualValue = value.ReplaceAll(new[] { " ", ",", "/", "\\", ";", ":" }, "");

            //Assert
            Assert.AreEqual(expected, actualValue);
        }

        /// <summary>
        /// Scenario: Test "RemoveASCIIControlCharacters" method with remove ascii control characters.
        /// Expectation: Method should return text without ascii control characters.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ASCII")]
        [TestMethod]
        // ReSharper disable once InconsistentNaming
        public void RemoveASCIIControlCharactersTest()
        {
            //Arrange
            const string value = "Enkele knelpunten bij beslag op girale effecten\u0002tegoeden";
            const string expected = "Enkele knelpunten bij beslag op girale effectentegoeden";

            //Act
            var actualValue = value.RemoveASCIIControlCharacters();

            //Assert
            Assert.AreEqual(expected, actualValue);
        }

        /// <summary>
        /// Scenario: Test "RemoveASCIIControlCharacters" method with Empty.
        /// Expectation: Method should return Empty.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ASCII")]
        [TestMethod]
        // ReSharper disable once InconsistentNaming
        public void RemoveASCIIControlCharactersNullTest()
        {
            //Arrange
            const string value = "";
            const string expected = "";

            //Act
            var actualValue = value.RemoveASCIIControlCharacters();

            //Assert
            Assert.AreEqual(expected, actualValue);
        }

        /// <summary>
        /// Scenario: Test "TrimStart" method when supplie empty string.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void TrimStartWhenSuppliedAnEmptyValueTest()
        {
            //Arrange
            const string publicationTitleName = "  ";
            const string expectedPublicationTitleName = "";

            //Act
            var actual = publicationTitleName.TrimStart("DIGIBIEB Collectie");

            //Assert
            Assert.AreEqual(expectedPublicationTitleName, actual);
        }

        /// <summary>
        /// Scenario: Test "TrimStart" method when supplied string has additional spaces.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void TrimStartWhenStringHasAdditionalSpacesTest()
        {
            //Arrange
            const string publicationTitleName = "DIGIBIEB collectie        Gezondheidsrecht";
            const string expectedPublicationTitleName = "Gezondheidsrecht";

            //Act
            var actual = publicationTitleName.TrimStart("DIGIBIEB Collectie");

            //Assert
            Assert.AreEqual(expectedPublicationTitleName, actual);
        }

        /// <summary>
        /// Scenario: Test "TrimStart" method.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void TrimStartTest()
        {
            //Arrange
            const string publicationTitleName = "DIGIBIEB collectie Gezondheidsrecht";
            const string expectedPublicationTitleName = "Gezondheidsrecht";

            //Act
            var actual = publicationTitleName.TrimStart("DIGIBIEB Collectie");

            //Assert
            Assert.AreEqual(expectedPublicationTitleName, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the null.
        /// </summary>
        /// <returns>
        /// Returns null
        /// </returns>
        private static string[] GetNull()
        {
            return null;
        }

        /// <summary>
        /// Gets the null string.
        /// </summary>
        /// <returns>
        /// Returns null
        /// </returns>
        private static string GetNullString()
        {
            return null;
        }

        #endregion
    }
}
