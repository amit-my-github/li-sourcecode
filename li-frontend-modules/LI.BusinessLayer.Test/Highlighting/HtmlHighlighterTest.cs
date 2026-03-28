using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Highlighting;
using LI.BusinessLayer.Highlighting.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using static System.FormattableString;

namespace LI.BusinessLayer.Test.Highlighting
{
    /// <summary>
    /// HTML highlighter test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class HtmlHighlighterTest : TestBase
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
        /// Scenario: Test method for "Highlight" with null.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HighlightWithNullTest()
        {
            //Act
            var actual = HtmlHighlighter.Highlight(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for "Highlight".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechten")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void HighlightTest()
        {
            //Arrange
            var request = new HtmlHighlightRequest
            {
                Html = System.Text.Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.Highlighting.HtmlHighlight3.html")),
                WordSeparators = ConfigurationParameter.WordSeparators
            };
            request.Terms.Add(new Term {Text = "recht", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0});
            request.Terms.Add(new Term { Text = "rechten", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            request.Terms.Add(new Term { Text = "Holland", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            request.Terms.Add(new Term { Text = "Holland Heineken House", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            request.Terms.Add(new Term { Text = "House", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            var expected = System.Text.Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.Highlighting.HtmlHighlight2.html"));

            //Act
            var actual = HtmlHighlighter.Highlight(request);

            //Assert
            Assert.IsNull(actual.CustomException);
            Assert.AreEqual(expected, actual.HighlightedText);
        }

        /// <summary>
        /// Scenario: Test method for "Highlight" max iteration.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechten")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void HighlightMaxIterationTest()
        {
            //Arrange
            var request = new HtmlHighlightRequest
            {
                Html = System.Text.Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.Highlighting.HtmlHighlight4.html")),
                WordSeparators = ConfigurationParameter.WordSeparators
            };
            request.Terms.Add(new Term { Text = "recht", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            request.Terms.Add(new Term { Text = "rechten", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            
            //Act
            var actual = HtmlHighlighter.Highlight(request);

            //Assert
            Assert.AreEqual(Invariant($"Highlighting prevented (Check-4). loop iteration > {Core.Common.Constants.Highlight.CancelHighlightingMaxIteration}"), actual.CustomException);
        }

        /// <summary>
        /// Scenario: Test method for "Highlight" when invalid tag position.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechten")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void HighlightInvalidTagPositionTest()
        {
            //Arrange
            var request = new HtmlHighlightRequest
            {
                Html = "This is test html recht > &lt;",
                WordSeparators = ConfigurationParameter.WordSeparators
            };
            request.Terms.Add(new Term { Text = "recht", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            request.Terms.Add(new Term { Text = "rechten", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            var expected = "This is test html recht > &lt;";

            //Act
            var actual = HtmlHighlighter.Highlight(request);

            //Assert
            Assert.IsNull(actual.CustomException);
            Assert.AreEqual(expected, actual.HighlightedText);
        }

        /// <summary>
        /// Scenario: Test method for "Highlight" when Surrounded By Tag.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LJN")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void HighlightWhenSurroundedByTagTest()
        {
            //Arrange
            var request = new HtmlHighlightRequest
            {
                Html = "This is test html <I>LJN</I> 2005",
                WordSeparators = ConfigurationParameter.WordSeparators
            };
            request.Terms.Add(new Term { Text = "LJN", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            var expected = "This is test html <I><b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">LJN</b></I> 2005";

            //Act
            var actual = HtmlHighlighter.Highlight(request);

            //Assert
            Assert.IsNull(actual.CustomException);
            Assert.AreEqual(expected, actual.HighlightedText);
        }

        /// <summary>
        /// Scenario: Test method for "Highlight" with surrounding words.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LJN")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void HighlightWithSurroundingWordsTest()
        {
            //Arrange
            var request = new HtmlHighlightRequest
            {
                Html = "This is test html LJN 2005",
                WordSeparators = ConfigurationParameter.WordSeparators
            };
            var term = new Term {Text = "LJN", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0};
            term.SurroundingWords.Add(new Word{PostText = " 2005", PreText = "html "});
            request.Terms.Add(term);
            var expected = "This is test html <b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">LJN</b> 2005";

            //Act
            var actual = HtmlHighlighter.Highlight(request);

            //Assert
            Assert.IsNull(actual.CustomException);
            Assert.AreEqual(expected, actual.HighlightedText);
        }

        /// <summary>
        /// Scenario: Test method for "Highlight" without tag.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechten")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void HighlightWithoutTagTest()
        {
            //Arrange
            var request = new HtmlHighlightRequest
            {
                Html = "This is test html recht ",
                WordSeparators = ConfigurationParameter.WordSeparators
            };
            request.Terms.Add(new Term { Text = "recht", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            request.Terms.Add(new Term { Text = "rechten", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            var expected = "This is test html <b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">recht</b> ";

            //Act
            var actual = HtmlHighlighter.Highlight(request);

            //Assert
            Assert.IsNull(actual.CustomException);
            Assert.AreEqual(expected, actual.HighlightedText);
        }

        /// <summary>
        /// Scenario: Test method for "Highlight" when tag at end.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechten")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void HighlightWhenTagAtEndTest()
        {
            //Arrange
            var request = new HtmlHighlightRequest
            {
                Html = "This is test html recht<br>",
                WordSeparators = ConfigurationParameter.WordSeparators
            };
            request.Terms.Add(new Term { Text = "recht", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            request.Terms.Add(new Term { Text = "rechten", ForegroundColor = Color.Black, BackgroundColor = Color.Yellow, Position = 0 });
            var expected = "This is test html <b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">recht</b><br>";

            //Act
            var actual = HtmlHighlighter.Highlight(request);

            //Assert
            Assert.IsNull(actual.CustomException);
            Assert.AreEqual(expected, actual.HighlightedText);
        }

        /// <summary>
        /// Scenario: Test method for "ReplaceSpecialWordSeparators".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.HtmlHighlighter.ReplaceSpecialWordSeparators(System.String)")]
        [TestMethod]
        public void ReplaceSpecialWordSeparatorsTest()
        {
            //Arrange
            const string text = "ok <TAB><LF><CR><SPC>";
            const string expected = "ok \t\n\r ";

            //Act
            var actual = HtmlHighlighter.ReplaceSpecialWordSeparators(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "ReplaceSpecialWordSeparators" with null.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ReplaceSpecialWordSeparatorsWithNullTest()
        {
            //Act
            var actual = HtmlHighlighter.ReplaceSpecialWordSeparators(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method for "RemoveBinaryCharacters".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void RemoveBinaryCharactersTest()
        {
            //Arrange
            var chars = new[]
            {
                Convert.ToChar(27),
                Convert.ToChar(28)
            };
            var html = "test" + new string(chars);

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("RemoveBinaryCharacters", new object[] { html }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("test  ", actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetPreOrPostWord" - Get pre word.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreWordTest()
        {
            //Arrange
            const string html = "<div class=\"docmetaheader metacontent\"><h4>NJ 2015/182: Werkgeversaansprakelijkheid; art. 7:658 BW; zorgplicht werkgever; strekking; aanvullende veiligheidsmaatregelen indien de plaats van werkzaamheden belet dat werkgever toezicht houdt op naleving instructies? Stelplicht werkgever; bijzondere eisen aan stelplicht zoals in HR 7 december 2012, NJ 2013/11, m.nt. T. Hartlief? In strijd met toepasselijke cao geen ongevallenverzekering afgesloten; art. 7:611 BW. Art. 6:74 BW; feitelijke grondslag vordering; aanvulling rechtsgronden.</h4> <table id=\"metaTabel\" style=\"width:100%\"> <tr> <th>Instantie:</th><td>Hoge Raad (Civiele kamer)</td> </tr> <tr> <th>Datum:</th><td>2014-12-05</td> </tr> <tr> <th>Magistraten:</th><td>Mrs. E.J. Numann, A.H.T. Heisterkamp, C.E. Drion, M.V. Polak, T.H. Tanja-van den Broek</td> </tr> <tr> <th>Zaaknr:</th><td>13/03613</td> </tr> <tr> <th>Conclusienemer:</th><td>A-G mr. G.R.B. van Peursem</td> </tr> <tr> <th>Annotator:</th><td>T. Hartlief</td> </tr> <tr> <th>Folio weergave:</th><td></td> </tr> </table> </div>";
            var position = html.IndexOf("6:74", 0, StringComparison.OrdinalIgnoreCase) - 1;
            const string expected = "Art. ";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetPreOrPostWord", new object[] { position, html, true }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetPreOrPostWord" - Get post word.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPostWordTest()
        {
            //Arrange
            const string html = "<div class=\"docmetaheader metacontent\"><h4>NJ 2015/182: Werkgeversaansprakelijkheid; art. 7:658 BW; zorgplicht werkgever; strekking; aanvullende veiligheidsmaatregelen indien de plaats van werkzaamheden belet dat werkgever toezicht houdt op naleving instructies? Stelplicht werkgever; bijzondere eisen aan stelplicht zoals in HR 7 december 2012, NJ 2013/11, m.nt. T. Hartlief? In strijd met toepasselijke cao geen ongevallenverzekering afgesloten; art. 7:611 BW. Art. 6:74 BW; feitelijke grondslag vordering; aanvulling rechtsgronden.</h4> <table id=\"metaTabel\" style=\"width:100%\"> <tr> <th>Instantie:</th><td>Hoge Raad (Civiele kamer)</td> </tr> <tr> <th>Datum:</th><td>2014-12-05</td> </tr> <tr> <th>Magistraten:</th><td>Mrs. E.J. Numann, A.H.T. Heisterkamp, C.E. Drion, M.V. Polak, T.H. Tanja-van den Broek</td> </tr> <tr> <th>Zaaknr:</th><td>13/03613</td> </tr> <tr> <th>Conclusienemer:</th><td>A-G mr. G.R.B. van Peursem</td> </tr> <tr> <th>Annotator:</th><td>T. Hartlief</td> </tr> <tr> <th>Folio weergave:</th><td></td> </tr> </table> </div>";
            const string term = "6:74";
            var position = html.IndexOf(term, 0, StringComparison.OrdinalIgnoreCase) + term.Length;
            const string expected = " BW; ";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetPreOrPostWord", new object[] { position, html, false }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetPreOrPostWord" - Text sitting in different Html block.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InDifferent")]
        [TestMethod]
        public void GetPreWordTextSittingInDifferentHtmlBlockTest()
        {
            //Arrange
            const string html = "<th scope=\"col\" class=\"right bottom border-row\"><p><em class=\"halfvet\">&gt; = 38</em></p></th><th scope=\"col\" class=\"right bottom border-row\"><p><em class=\"halfvet\">37</em></p></th>";
            const string term = "37";
            var position = html.IndexOf(term, 0, StringComparison.OrdinalIgnoreCase) -1;
            const string expected = " = 38";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetPreOrPostWord", new object[] { position, html, true }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetPreOrPostWord" - Text sitting at end with incomplete tag.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InDifferent")]
        [TestMethod]
        public void GetPostWordTextAtEndWithIncompleteTagTest()
        {
            //Arrange
            const string html = "<th scope=\"col\" class=\"right bottom border-row\"><p><em class=\"halfvet\">&gt; = 38</em></p></th><th scope=\"col\" class=\"right bottom border-row\"><p><em class=\"halfvet\">37<p";
            const string term = "37";
            var position = html.IndexOf(term, 0, StringComparison.OrdinalIgnoreCase) + term.Length;
            const string expected = "";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetPreOrPostWord", new object[] { position, html, false }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetPreOrPostWord" - Text sitting at end with incorrect tag.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InDifferent")]
        [TestMethod]
        public void GetPostWordTextAtEndWithIncorrectTagTest()
        {
            //Arrange
            const string html = "<th scope=\"col\" class=\"right bottom border-row\"><p><em class=\"halfvet\">&gt; = 38</em></p></th><th scope=\"col\" class=\"right bottom border-row\"><p><em class=\"halfvet\">37>p";
            const string term = "37";
            var position = html.IndexOf(term, 0, StringComparison.OrdinalIgnoreCase) + term.Length;
            const string expected = "";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetPreOrPostWord", new object[] { position, html, false }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetPreOrPostWord" - word is captured at the position where content ends.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPostWordTextAtTheEndOfContentTest()
        {
            //Arrange
            const string html = "<div class=\"docmetaheader metacontent\"> <h4>NJ 2015/182: Werkgeversaansprakelijkheid; art. 7:658 BW; zorgplicht werkgever; strekking; aanvullende veiligheidsmaatregelen indien de plaats van werkzaamheden belet dat werkgever toezicht houdt op naleving instructies? Stelplicht werkgever; bijzondere eisen aan stelplicht zoals in HR 7 december 2012, NJ 2013/11, m.nt. T. Hartlief? In strijd met toepasselijke cao geen ongevallenverzekering afgesloten; art. 7:611 BW. Art. 6:74 BW; feitelijke grondslag vordering; aanvulling rechtsgronden.</h4> <table id=\"metaTabel\" style=\"width:100%\"> <tr> <th>Instantie:</th><td>Hoge Raad (Civiele kamer)</td> </tr> <tr> <th>Datum:</th><td>2014-12-05</td> </tr> <tr> <th>Magistraten:</th><td>Mrs. E.J. Numann, A.H.T. Heisterkamp, C.E. Drion, M.V. Polak, T.H. Tanja-van den Broek</td> </tr> <tr> <th>Zaaknr:</th><td>13/03613</td> </tr> <tr> <th>Conclusienemer:</th><td>A-G mr. G.R.B. van Peursem</td> </tr> <tr> <th>Annotator:</th><td>T. Hartlief</td> </tr> <tr> <th>Folio weergave</th><td></td></tr></table></div>";
            const string term = "weergave";
            var position = html.IndexOf(term, 0, StringComparison.OrdinalIgnoreCase) + term.Length;
            const string expected = "";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetPreOrPostWord", new object[] { position, html, false }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetPreOrPostWord" - word is captured near to the position where content ends (so there are still a bit characters (less than total strict highlighting word lookup length) behind the captured word).
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPostWordTextNearToTheEndOfContentTest()
        {
            //Arrange
            const string html = "<div><div><p class=\"plattetekst\">Van Zundert bespreekt, zoals de titel al aangeeft, ontwikkelingen in planschade en nadeelcompensatie en gaat daarbij onder meer in op de nog niet in werking getreden afdeling 4.5 Awb die de nadeelcompensatie regelt in relatie tot de Omgevingswet en op de omvang van het normaal maatschappelijk risico.</p> </div> </div> ";
            const string term = "risico";
            var position = html.IndexOf(term, 0, StringComparison.OrdinalIgnoreCase) + term.Length;
            const string expected = ".   ";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetPreOrPostWord", new object[] { position, html, false }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetPreOrPostWord" - a non existing term.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreWordTextForNonExistingTermTest()
        {
            //Arrange
            const string html = "some pdf text";
            const string term = "notfound";
            var position = html.IndexOf(term, 0, StringComparison.OrdinalIgnoreCase) - 1;
            const string expected = "";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetPreOrPostWord", new object[] { position, html, true }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "SubstituteScriptTag" and "RevertSubstituteScriptTag".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SubstituteScriptTagAndRevertSubstituteScriptTagTest()
        {
            //Arrange
            var html = System.Text.Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.Highlighting.HtmlHighlight1.html"));
            
            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var args = new object[] { html, null };
            var actual = po.InvokeStatic("SubstituteScriptTag", args, CultureInfo.InvariantCulture);
            var savedScripts = args[1] as ICollection<string>;

            var actual2 = po.InvokeStatic("RevertSubstituteScriptTag", new[] { actual, savedScripts }, CultureInfo.InvariantCulture);
            
            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual2);
            Assert.IsNotNull(savedScripts);
            Assert.AreEqual(4, savedScripts.Count);
            Assert.AreEqual(html, actual2);
        }

        /// <summary>
        /// Scenario: Test method for "SubstituteStyleTag" and "RevertSubstituteStyleTag".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SubstituteStyleTagAndRevertSubstituteStyleTagTest()
        {
            //Arrange
            var html = System.Text.Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.Highlighting.HtmlHighlight1.html"));

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var args = new object[] { html, null };
            var actual = po.InvokeStatic("SubstituteStyleTag", args, CultureInfo.InvariantCulture);
            var savedStyles = args[1] as ICollection<string>;

            var actual2 = po.InvokeStatic("RevertSubstituteStyleTag", new[] { actual, savedStyles }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual2);
            Assert.IsNotNull(savedStyles);
            Assert.AreEqual(1, savedStyles.Count);
            Assert.AreEqual(html, actual2);
        }

        /// <summary>
        /// Scenario: Test method for "GetEncodedTerms".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Prejudiciële")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void GetEncodedTermsTest()
        {
            //Arrange
            var terms = new List<Term>
            {
                new Term {Text = "Prejudiciële"},
                new Term {Text = "recht"},
                new Term {Text = "<I>NJ</I> 2005, 1"}
            };

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetEncodedTerms", new object[] { terms }, CultureInfo.InvariantCulture) as ICollection<Term>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("Prejudici&#235;le", actual.ElementAt(0).Text);
            Assert.AreEqual("recht", actual.ElementAt(1).Text);
            Assert.AreEqual("<I>NJ</I> 2005, 1", actual.ElementAt(2).Text);
        }

        /// <summary>
        /// Scenario: Test method for "GetPartialTerms".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "nj")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "gw")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void GetPartialTermsTest()
        {
            //Arrange
            var terms = new List<Term>
            {
                new Term {Text = "recht"},
                new Term {Text = "law"},
                new Term {Text = "recht auto"},
                new Term {Text = "nj"},
                new Term {Text = "nj 2005"},
                new Term {Text = "gw"}
            };

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("GetPartialTerms", new object[] { terms }, CultureInfo.InvariantCulture) as Dictionary<int, ICollection<int>>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(0, actual.Keys.ElementAt(0));
            Assert.AreEqual(1, actual[0].Count);
            Assert.AreEqual(2, actual[0].ElementAt(0));
            Assert.AreEqual(3, actual.Keys.ElementAt(1));
            Assert.AreEqual(1, actual[3].Count);
            Assert.AreEqual(4, actual[3].ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method for "CleanupText".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void CleanupTextTest()
        {
            //Arrange
            const string html = "<div class=\"docmetaheader metacontent\"> <h4> NJ 2015/182</h4> </div>";
            const string expected = " NJ 2015/182 ";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("CleanupText", new object[] { html }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "CleanupText" with space.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void CleanupTextWithSpaceTest()
        {
            //Arrange
            const string html = "<div class=\"docmetaheader metacontent\"> <h4></h4> </div>";
            const string expected = " ";

            //Act
            var po = new PrivateType(typeof(HtmlHighlighter));
            var actual = po.InvokeStatic("CleanupText", new object[] { html }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}