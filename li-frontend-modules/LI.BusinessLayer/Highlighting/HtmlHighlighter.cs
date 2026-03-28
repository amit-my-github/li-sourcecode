using LI.BusinessLayer.Highlighting.Data;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static System.FormattableString;

namespace LI.BusinessLayer.Highlighting
{
    /// <summary>
    /// HTML highlighter class
    /// </summary>
    public static class HtmlHighlighter
    {
        #region Member variables

        /// <summary>
        /// The substitute script tag
        /// </summary>
        private const string SubstituteScriptTagFormat = "<RemovedScript id=\"{0}\" />";

        /// <summary>
        /// The substitute style tag
        /// </summary>
        private const string SubstituteStyleTagFormat = "<RemovedStyle id=\"{0}\" />";

        /// <summary>
        /// The first highlight color
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2211:NonConstantFieldsShouldNotBeVisible")]
        public static readonly Color FirstHighlightColor = Color.Yellow;

        /// <summary>
        /// The foreground highlight color
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2211:NonConstantFieldsShouldNotBeVisible")]
        public static readonly Color ForegroundHighlightColor = Color.Black;

        #endregion

        #region Methods

        /// <summary>
        /// Highlight HTML.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTML highlight response
        /// </returns>
        public static HtmlHighlightResponse Highlight(HtmlHighlightRequest request)
        {
            if (request != null)
            {
                var html = request.Html;
                if (!string.IsNullOrWhiteSpace(html) && request.Terms.Count > 0)
                {
                    request.WordSeparators = ReplaceSpecialWordSeparators(request.WordSeparators);
                    
                    html = SubstituteScriptTag(html, out var savedScripts);
                    html = SubstituteStyleTag(html, out var savedStyles);
                    html = ReplaceNewLineAndWhiteSpace(html);

                    //Convert all normal text into one uniform normalized html text because of diacritics
                    var highlightingInstance = new HighlightingInstance();
                    var replaceDelegate = new MatchEvaluator(highlightingInstance.HighlightingMatchReplaceHandler);
                    var expression = new Regex(HtmlRegex.HtmlBlock, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(300));
                    html = expression.Replace(html, replaceDelegate);

                    //Get a list of all possible subsets for a word cluster
                    var partialTermIndexes = GetPartialTerms(request.Terms);

                    //Copy the term list into a html encoded term list, because of occurrence of diacritics
                    var finalTerms = GetEncodedTerms(request.Terms);

                    //Process each word cluster and highlight them
                    for (var i = finalTerms.Count - 1; i >= 0; i--)
                    {
                        var term = finalTerms.ElementAt(i);
                        if (!string.IsNullOrWhiteSpace(term.Text))
                        {
                            html = HighlightTerm(html, request.WordSeparators, finalTerms, i, term, partialTermIndexes, out var customException);
                            if (!string.IsNullOrWhiteSpace(customException))
                            {
                                return new HtmlHighlightResponse
                                {
                                    CustomException = customException
                                };
                            }
                        }
                    }
                    html = RevertSubstituteScriptTag(html, savedScripts);
                    html = RevertSubstituteStyleTag(html, savedStyles);
                }
                return new HtmlHighlightResponse
                {
                    HighlightedText = html
                };
            }
            return null;
        }
        
        /// <summary>
        /// Replaces the special word separators.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns text
        /// </returns>
        public static string ReplaceSpecialWordSeparators(string text)
        {
            return !string.IsNullOrWhiteSpace(text) ? text.Replace("<TAB>", "\t").Replace("<LF>", "\n").Replace("<CR>", "\r").Replace("<SPC>", " ") : string.Empty;
        }

        /// <summary>
        /// Gets the related terms from HTML.
        /// </summary>
        /// <param name="termResult">The term result.</param>
        /// <param name="html">The HTML.</param>
        public static void GetRelatedTermsFromHtml(TermResult termResult, string html)
        {
            if (termResult == null || termResult.Terms.Count == 0 || string.IsNullOrWhiteSpace(html))
            {
                return;
            }
            var relatedTermsFinal = new Dictionary<int, string>();
            foreach (var term in termResult.Terms)
            {
                if (term.Text.Trim().Contains(" "))
                {
                    // If there are multiple words like, [word1 word2]
                    var relatedTerms = GetRelatedTerms(term.Text, html);
                    if (relatedTerms != null && relatedTerms.Count > 0)
                    {
                        foreach (var relatedTerm in relatedTerms)
                        {
                            if (!relatedTermsFinal.ContainsValue(relatedTerm))
                            {
                                relatedTermsFinal.Add(relatedTermsFinal.Count, relatedTerm);
                            }
                        }
                    }
                }
            }
            foreach (var item in relatedTermsFinal)
            {
                if (!string.IsNullOrWhiteSpace(item.Value) && !IsTermExist(termResult.Terms, item.Value))
                {

                    var newTerm = new Term
                    {
                        Text = item.Value.Trim(),
                        Position = 0,   // While actual highlighting, position is not needed (For now, in HTML)
                        ForegroundColor = ForegroundHighlightColor,
                        BackgroundColor = FirstHighlightColor
                    };
                    termResult.Terms.Add(newTerm);
                }
            }
        }

        /// <summary>
        /// Substitutes the script tag.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <param name="savedScripts">The saved scripts.</param>
        /// <returns>
        /// Returns HTML
        /// </returns>
        private static string SubstituteScriptTag(string html, out ICollection<string> savedScripts)
        {
            savedScripts = new List<string>();
            const string scriptStartTag = "<script";
            const string scriptEndTag = "</script>";

            //Find a <script> tag section
            var startPosition = 0;
            do
            {
                startPosition = html.IndexOf(scriptStartTag, startPosition, StringComparison.OrdinalIgnoreCase);
                if (startPosition > -1)
                {
                    var endPosition = html.IndexOf(scriptEndTag, startPosition, StringComparison.OrdinalIgnoreCase);
                    if (endPosition > -1)
                    {
                        savedScripts.Add(html.Substring(startPosition, endPosition + scriptEndTag.Length - startPosition));
                        var replacedTag = string.Format(CultureInfo.InvariantCulture, SubstituteScriptTagFormat, (savedScripts.Count - 1).ToString(CultureInfo.InvariantCulture));
                        var tempText = string.Empty;
                        if (startPosition > 0)
                        {
                            tempText = html.Substring(0, startPosition);
                        }
                        html = endPosition + scriptEndTag.Length < html.Length - 1
                            ? tempText + replacedTag + html.Substring(endPosition + scriptEndTag.Length)
                            : tempText + replacedTag;
                    }

                    startPosition = startPosition + 1;
                }
            } while (startPosition > -1);

            return html;
        }

        /// <summary>
        /// Substitutes the style tag.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <param name="savedStyles">The saved styles.</param>
        /// <returns>
        /// Returns HTML
        /// </returns>
        private static string SubstituteStyleTag(string html, out ICollection<string> savedStyles)
        {
            savedStyles = new List<string>();
            const string styleStartTag = "<style";
            const string styleEndTag = "</style>";

            //Find a <style> tag section
            var startPosition = 0;
            do
            {
                startPosition = html.IndexOf(styleStartTag, startPosition, StringComparison.OrdinalIgnoreCase);
                if (startPosition > -1)
                {
                    var endPosition = html.IndexOf(styleEndTag, startPosition, StringComparison.OrdinalIgnoreCase);
                    if (endPosition > -1)
                    {
                        savedStyles.Add(html.Substring(startPosition, endPosition + styleEndTag.Length - startPosition));
                        var replacedTag = string.Format(CultureInfo.InvariantCulture, SubstituteStyleTagFormat, (savedStyles.Count - 1).ToString(CultureInfo.InvariantCulture));
                        var tempText = string.Empty;
                        if (startPosition > 0)
                        {
                            tempText = html.Substring(0, startPosition);
                        }
                        html = endPosition + styleEndTag.Length < html.Length - 1
                            ? tempText + replacedTag + html.Substring(endPosition + styleEndTag.Length)
                            : tempText + replacedTag;
                    }

                    startPosition = startPosition + 1;
                }
            } while (startPosition > -1);

            return html;
        }

        /// <summary>
        /// Reverts the substitute style tag.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <param name="savedStyles">The saved styles.</param>
        /// <returns>
        /// Returns HTML
        /// </returns>
        private static string RevertSubstituteStyleTag(string html, ICollection<string> savedStyles)
        {
            if (savedStyles != null && savedStyles.Count > 0 && !string.IsNullOrWhiteSpace(html))
            {
                for (var i = 0; i < savedStyles.Count; i++)
                {
                    var replacedTag = string.Format(CultureInfo.InvariantCulture, SubstituteStyleTagFormat, i.ToString(CultureInfo.InvariantCulture));
                    html = html.Replace(replacedTag, savedStyles.ElementAt(i));
                }
            }
            return html;
        }

        /// <summary>
        /// Reverts the substitute script tag.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <param name="savedScripts">The saved scripts.</param>
        /// <returns>
        /// Returns HTML
        /// </returns>
        private static string RevertSubstituteScriptTag(string html, ICollection<string> savedScripts)
        {
            if (savedScripts != null && savedScripts.Count > 0 && !string.IsNullOrWhiteSpace(html))
            {
                for (var i = 0; i < savedScripts.Count; i++)
                {
                    var replacedTag = string.Format(CultureInfo.InvariantCulture, SubstituteScriptTagFormat, i.ToString(CultureInfo.InvariantCulture));
                    html = html.Replace(replacedTag, savedScripts.ElementAt(i));
                }
            }
            return html;
        }

        /// <summary>
        /// Replaces the new line and white space.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns text
        /// </returns>
        private static string ReplaceNewLineAndWhiteSpace(string text)
        {
            return !string.IsNullOrEmpty(text) ? text.Replace("\n", " ").Replace("\r", " ").Replace("\t", " ").Replace("  ", " ") : string.Empty;
        }

        /// <summary>
        /// Gets the encoded terms.
        /// </summary>
        /// <param name="terms">The terms.</param>
        /// <returns>
        /// Returns terms
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        private static ICollection<Term> GetEncodedTerms(ICollection<Term> terms)
        {
            var finalTerms = new List<Term>();
            foreach (var term in terms)
            {
                var newTerm = term;
                newTerm.Text = term.Text.ToHtmlEncode(); //Text: Prejudiciële
                newTerm.Text = newTerm.Text.Replace("&gt;", ">").Replace("&lt;", "<"); //e.g. <I>NJ</I> 2005, 1
                finalTerms.Add(newTerm);
            }
            return finalTerms;
        }

        /// <summary>
        /// Gets the partial terms.
        /// </summary>
        /// <param name="terms">The terms.</param>
        /// <returns>
        /// Returns partial term indexes
        /// </returns>
        private static Dictionary<int, ICollection<int>> GetPartialTerms(ICollection<Term> terms)
        {
            var partialTermIndexes = new Dictionary<int, ICollection<int>>();
            if (terms != null && terms.Count > 0)
            {
                for (var i = 0; i < terms.Count; i++)
                {
                    var mainTerm = terms.ElementAt(i);
                    var indexes = new List<int>();
                    for (var j = 0; j < terms.Count; j++)
                    {
                        if (i != j)
                        {
                            var subTerm = terms.ElementAt(j);
                            if (!string.IsNullOrWhiteSpace(subTerm.Text) && !string.IsNullOrWhiteSpace(mainTerm.Text) && subTerm.Text.Trim().IndexOf(mainTerm.Text.Trim(), StringComparison.OrdinalIgnoreCase) > -1)
                            {
                                indexes.Add(j);
                            }
                        }
                    }
                    if (indexes.Count > 0)
                    {
                        partialTermIndexes.Add(i, indexes);
                    }
                }
            }
            return partialTermIndexes;
        }

        /// <summary>
        /// Highlights the term.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <param name="wordSeparators">The word separators.</param>
        /// <param name="finalTerms">The final terms.</param>
        /// <param name="termIndex">Index of the term.</param>
        /// <param name="term">The term.</param>
        /// <param name="partialTermIndexes">The partial term indexes.</param>
        /// <param name="customException">The custom exception.</param>
        /// <returns>
        /// Returns HTML
        /// </returns>
        private static string HighlightTerm(string html, string wordSeparators, ICollection<Term> finalTerms, int termIndex, Term term, Dictionary<int, ICollection<int>> partialTermIndexes, out string customException)
        {
            customException = string.Empty;
            const string bodyStart = "<body";
            var shouldIncreasePosition = true;

            var position = html.IndexOf(bodyStart, StringComparison.OrdinalIgnoreCase);
            position = position > -1 ? position + bodyStart.Length : 0;
            var counter = 1;

            while (position >= 0 && position < html.Length)
            {
                var changedHtmlCode = string.Empty;
                counter++;
                if (counter > Core.Common.Constants.Highlight.CancelHighlightingMaxIteration)
                {
                    customException = Invariant($"Highlighting prevented (Check-4). loop iteration > {Core.Common.Constants.Highlight.CancelHighlightingMaxIteration}");
                    break;
                }
                // Check if this word cluster needs to be highlighted
                if (WordHighlighting(partialTermIndexes, finalTerms, ref position, ref html, termIndex, wordSeparators, ref shouldIncreasePosition))
                {
                    var actualWord = html.Substring(position, term.Text.Length);
                    
                    changedHtmlCode = "<b data-highlight=\"true\" style=\"color:#" + GetHexCode(term.ForegroundColor) + ";background-color:#" + GetHexCode(term.BackgroundColor) + "\">" + actualWord + "</b>";
                    
                    // Search in the html document for this word cluster and replace this by the html replacement code
                    html = html.Remove(position, term.Text.Length);
                    html = html.Insert(position, changedHtmlCode);
                }

                // Move the starting position upwards, so the next search activity will be possible for the same word cluster in the text content
                if (position >= 0)
                {
                    if (changedHtmlCode.Length > 0)
                    {
                        position = position + changedHtmlCode.Length;
                    }
                    else if (shouldIncreasePosition)
                    {
                        // <a id="lnk_id-43b1d2b3-31c1-4237-a856-3f3333a8ad94" href="http://www.kluwer.nl/navigatorPro/displayDocument.jsp?docid=PUMA/id-2051_1996-09-25_r03920860_ab-1997-5_dosred%" onclick="redirectLocal(this);return false;">AB 1997/5</a> m.nt. FM; ABRvS 15 oktober 1993
                        // Locating [ab], finds hit @ r03920860_ab-1997, which is invalidated correctly (WordHighlighting()=false) due to its within attribute. In this case, WordHighlighting function increases iPosition to be now at the start of [AB 1997/5]
                        // Now, HTMLHighlighting (this) function comes in this block and was increasing iPosition to no. of character again (below commented line), which resulted into [ab] being not highlighted.
                        // To correct the problem, WordHighlighting function suggests the caller-this function whether it should really increase the iPosition or not

                        position = position + term.Text.Length;
                    }
                }
            }
            return html;
        }

        /// <summary>
        /// Gets the hexadecimal code.
        /// </summary>
        /// <param name="color">The color.</param>
        /// <returns>
        /// Returns hexadecimal code
        /// </returns>
        private static string GetHexCode(Color color)
        {
            return color.R.ToString("X", CultureInfo.InvariantCulture).PadLeft(2, '0') + color.G.ToString("X", CultureInfo.InvariantCulture).PadLeft(2, '0') + color.B.ToString("X", CultureInfo.InvariantCulture).PadLeft(2, '0');
        }

        /// <summary>
        /// Highlights the word.
        /// </summary>
        /// <param name="partialTermIndexes">The partial term indexes.</param>
        /// <param name="finalTerms">The final terms.</param>
        /// <param name="position">The position.</param>
        /// <param name="html">The HTML.</param>
        /// <param name="termIndex">Index of the term.</param>
        /// <param name="wordSeparators">The word separators.</param>
        /// <param name="shouldIncreasePosition">if set to <c>true</c> if increase position.</param>
        /// <returns>
        /// Returns  <c>true</c> if allow highlighting.
        /// </returns>
        // ReSharper disable once RedundantAssignment
        private static bool WordHighlighting(Dictionary<int, ICollection<int>> partialTermIndexes, ICollection<Term> finalTerms, ref int position, ref string html, int termIndex, string wordSeparators, ref bool shouldIncreasePosition)
        {
            var isHighlightWord = false;
            shouldIncreasePosition = true;

            if (finalTerms != null && finalTerms.Count > 0 && position > -1 && !string.IsNullOrWhiteSpace(html) && termIndex > -1 && !string.IsNullOrWhiteSpace(wordSeparators))
            {
                wordSeparators = wordSeparators.Replace(">", "").Replace("<", "");
                var termText = finalTerms.ElementAt(termIndex).Text;

                //Look for the first occurrence of the word cluster in the text
                position = html.IndexOf(termText, position, StringComparison.OrdinalIgnoreCase);
                isHighlightWord = position > -1;

                position = GetPosition(position, html, wordSeparators, termText, ref isHighlightWord, ref shouldIncreasePosition);
                isHighlightWord = GetHighlightWord(partialTermIndexes, finalTerms, position, html, termIndex, termText, isHighlightWord);

                if (isHighlightWord && position > 0 && position < html.Length)
                {
                    var wordInHtml = new Word
                    {
                        PreText = GetPreOrPostWord(position - 1, html, true),
                        PostText = GetPreOrPostWord(position + termText.Length, html, false)
                    };
                    var surroundingWordsSolr = finalTerms.ElementAt(termIndex).SurroundingWords;
                    if (surroundingWordsSolr != null && surroundingWordsSolr.Count > 0)
                    {
                        var postTextWithoutMultipleSpace = Regex.Replace(wordInHtml.PostText, @"\s{2,}", " ", RegexOptions.None, TimeSpan.FromSeconds(60));
                        isHighlightWord = surroundingWordsSolr.FirstOrDefault(x => x.PreText.EndsWith(wordInHtml.PreText, StringComparison.Ordinal) || x.PostText.StartsWith(wordInHtml.PostText, StringComparison.Ordinal) || x.PostText.StartsWith(postTextWithoutMultipleSpace, StringComparison.Ordinal)) != null;
                    }
                }

            }

            return isHighlightWord;
        }

        /// <summary>
        /// Gets the position.
        /// </summary>
        /// <param name="position">The position.</param>
        /// <param name="html">The HTML.</param>
        /// <param name="wordSeparators">The word separators.</param>
        /// <param name="termText">The term text.</param>
        /// <param name="isHighlightWord">if set to <c>true</c> then highlight word.</param>
        /// <param name="shouldIncreasePosition">if set to <c>true</c> then increase position.</param>
        /// <returns>
        /// Returns position
        /// </returns>
        private static int GetPosition(int position, string html, string wordSeparators, string termText, ref bool isHighlightWord, ref bool shouldIncreasePosition)
        {
            if (isHighlightWord)
            {
                var startPosition = html.IndexOf("<", position, StringComparison.Ordinal);
                if (startPosition < 0)
                {
                    startPosition = html.Length;
                }
                var findPosition = html.IndexOf("&lt;", position, StringComparison.Ordinal);
                if (findPosition < 0)
                {
                    findPosition = html.Length;
                }
                startPosition = Math.Min(startPosition, findPosition);

                var endPosition = html.IndexOf(">", position, StringComparison.Ordinal);
                if (endPosition < 0)
                {
                    endPosition = html.Length;
                }
                findPosition = html.IndexOf("&gt;", position, StringComparison.Ordinal);
                if (findPosition < 0)
                {
                    findPosition = html.Length;
                }
                endPosition = Math.Min(endPosition, findPosition);

                isHighlightWord = startPosition <= endPosition;
                if (!isHighlightWord)
                {
                    if (endPosition > position) // Just to be more sure that offset is increased really
                    {
                        shouldIncreasePosition = false;
                    }
                    position = endPosition;
                }
            }

            char character;
            if (isHighlightWord && position > 0)
            {
                // Get the character just before the found word cluster
                character = html[position - 1];

                // If it is a html document check for the existence of a tag just before the found word cluster
                if (character == '>' && termText.Length > 3)
                {
                    var subHighlightText = CleanupText(html.Substring(Math.Max(0, position - 100), Math.Min(position, 100)));
                    if (subHighlightText.Length > 0)
                    {
                        character = subHighlightText[subHighlightText.Length - 1];
                    }
                }

                // Check if this character is a word separator
                if (character == '>')
                {
                    // Eg. <I>LJN</I> 
                    isHighlightWord = true;
                }
                else
                {
                    isHighlightWord = wordSeparators.IndexOf(character) >= 0;
                }
            }
            if (isHighlightWord && position < html.Length - termText.Length)
            {
                // Get the character just after the found word cluster
                character = html[position + termText.Length];

                // If it is a html document check for the existence of a tag just after the found word cluster
                if (character == '<' && termText.Length > 3)
                {
                    var cluster = CleanupText(html.Substring(position + termText.Length, Math.Min(50, html.Length - position - termText.Length)));
                    character = cluster.Length > 0 ? cluster[0] : character;
                }

                // Check if this character is a word separator
                if (character == '<')
                {
                    // Eg. <I>LJN</I> 
                    isHighlightWord = true;
                }
                else
                {
                    isHighlightWord = wordSeparators.IndexOf(character) >= 0;
                }
            }
            return position;
        }

        /// <summary>
        /// Cleanups the text.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <returns>
        /// Returns HTML
        /// </returns>
        private static string CleanupText(string html)
        {
            var cleanedText = html;
            if (!string.IsNullOrWhiteSpace(html))
            {
                // Filter all not plain text characters out of the content
                cleanedText = RemoveBinaryCharacters(html);

                // Do have to cleanup html tags? If yes, remove all the tags
                cleanedText = Regex.Replace(cleanedText, "<.*?>", " ", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled, TimeSpan.FromSeconds(300));
                
                // Remove all cr, lf and double spaces
                if (cleanedText.Length > 0)
                {
                    cleanedText = ReplaceNewLineAndWhiteSpace(cleanedText);
                    cleanedText = Regex.Replace(cleanedText, @"\s+", " ", RegexOptions.None, TimeSpan.FromSeconds(60));
                }
            }
            return cleanedText;
        }

        /// <summary>
        /// Removes the binary characters.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <returns>
        /// Returns HTML
        /// </returns>
        private static string RemoveBinaryCharacters(string html)
        {
            var cleanedText = html;
            if (!string.IsNullOrWhiteSpace(html))
            {
                var sbText = new StringBuilder();
                for (var i = 0; i <= html.Length - 1; i++)
                {
                    var ch = Convert.ToInt64(html[i]);
                    if (ch == 9L || ch == 10L || ch == 13L || (ch >= 32L && ch <= 55295L) || (ch >= 57344L && ch <= 65533L) || (ch >= 65536L && ch <= 1114111L))
                    {
                        sbText.Append(html[i]);
                    }
                    else
                    {
                        sbText.Append(" ");
                    }
                }
                cleanedText = sbText.ToString();
            }
            return cleanedText;
        }

        /// <summary>
        /// Gets the highlight word.
        /// </summary>
        /// <param name="partialTermIndexes">The partial term indexes.</param>
        /// <param name="finalTerms">The final terms.</param>
        /// <param name="position">The position.</param>
        /// <param name="html">The HTML.</param>
        /// <param name="termIndex">Index of the term.</param>
        /// <param name="termText">The term text.</param>
        /// <param name="isHighlightWord">if set to <c>true</c> if highlight word.</param>
        /// <returns>
        /// Returns <c>true</c> if highlight word
        /// </returns>
        private static bool GetHighlightWord(Dictionary<int, ICollection<int>> partialTermIndexes, ICollection<Term> finalTerms, int position, string html, int termIndex, string termText, bool isHighlightWord)
        {
            // Check if the found word cluster is not participating in a larger word cluster construction
            // It seems that, following part is written just to avoid a term to highlight more than once 
            // For ex, [melding betalingsonmacht], [melding]  and [betalingsonmacht] are three terms to be highlighted
            // [partialTermIndexes] array stores position of such overlapping terms. Following code will not allow to highlight
            // term like, [betalingsonmacht] if it is preceded by [melding] since it will be highlighted when turn of [melding betalingsonmacht] comes!
            if (isHighlightWord && partialTermIndexes.ContainsKey(termIndex) && partialTermIndexes[termIndex].Count > 0)
            {
                var biggerTermList = partialTermIndexes[termIndex];
                var subIndex = 0;
                while (subIndex < biggerTermList.Count && isHighlightWord)
                {
                    var subTermText = finalTerms.ElementAt(biggerTermList.ElementAt(subIndex)).Text;
                    // Get position in larger term what is the start of the same term which could be highlighted
                    var startPosition = subTermText.IndexOf(termText, StringComparison.OrdinalIgnoreCase);
                    // Get text part out of the sentence before the same term
                    var subHighlightText = string.Empty;
                    if (startPosition > 0 && position - startPosition >= 0)
                    {
                        subHighlightText = CleanupText(html.Substring(position - startPosition, startPosition));
                    }

                    // Get text part out of the sentence after the same term and formulate the complete word cluster
                    if (startPosition >= 0 && position + subTermText.Length - startPosition < html.Length)
                    {
                        subHighlightText = subHighlightText + termText + CleanupText(html.Substring(position + termText.Length, subTermText.Length - termText.Length - startPosition));
                    }

                    // Check if the larger term is of appliance for this term on this position in the text
                    isHighlightWord = !string.Equals(subHighlightText.Trim(), subTermText.Trim(), StringComparison.OrdinalIgnoreCase);

                    // If checking on larger terms has failed to match, continue by increasing the index counter
                    if (isHighlightWord)
                    {
                        subIndex = subIndex + 1;
                    }
                }
            }
            return isHighlightWord;
        }

        /// <summary>
        /// Gets the pre or post word.
        /// </summary>
        /// <param name="position">The position.</param>
        /// <param name="html">The HTML.</param>
        /// <param name="isPreWord">if set to <c>true</c> if pre word.</param>
        /// <returns>
        /// Returns word
        /// </returns>
        private static string GetPreOrPostWord(int position, string html, bool isPreWord)
        {
            var nextCharPosition = position;
            var nextMove = true;
            var isExit = false;
            var counter = 0;
            var characters = new List<char>();
            
            do
            {
                if (nextCharPosition < 0 || nextCharPosition > html.Length - 1)
                {
                    break;
                }

                var character = html[nextCharPosition];
                if (character != '>' && character != '<' && nextMove)
                {
                    characters.Add(character);
                    nextCharPosition = isPreWord ? nextCharPosition - 1 : nextCharPosition + 1;
                    if (characters.Count >= Core.Common.Constants.Highlight.StrictHighlightWordLookupLength)
                    {
                        isExit = true;
                    }
                }
                else
                {
                    position = nextCharPosition;
                    var startPosition = isPreWord
                        ? html.LastIndexOf("<", position, StringComparison.OrdinalIgnoreCase)
                        : html.IndexOf("<", position, StringComparison.OrdinalIgnoreCase);

                    if (startPosition < 0)
                    {
                        startPosition = html.Length;
                    }
                    var endPosition = isPreWord
                        ? html.LastIndexOf(">", position, StringComparison.OrdinalIgnoreCase)
                        : html.IndexOf(">", position, StringComparison.OrdinalIgnoreCase);

                    if (endPosition < 0)
                    {
                        endPosition = html.Length;
                    }
                    if ((isPreWord && startPosition == 0) || (endPosition == html.Length - 1))
                    {
                        break;
                    }
                    
                    if (startPosition <= endPosition)
                    {
                        if (isPreWord)
                        {
                            nextCharPosition = startPosition;
                            nextCharPosition = nextCharPosition - 1;
                        }
                        else
                        {
                            nextCharPosition = endPosition;
                            nextCharPosition = nextCharPosition + 1;
                        }
                    }
                    else
                    {
                        nextMove = false;
                    }
                }

                counter = counter + 1;
                if (counter > 200) // just in case something went wrong terminate a loop 
                {
                    break;
                }
            }
            while (!isExit);

            if (isPreWord && characters.Count > 0)
            {
                characters.Reverse();
            }
            return new string(characters.ToArray());
        }

        /// <summary>
        /// Determines whether the specified terms is term exist.
        /// </summary>
        /// <param name="terms">The terms.</param>
        /// <param name="term">The term.</param>
        /// <returns>
        /// Returns <c>true</c> if the specified terms is term exist; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsTermExist(ICollection<Term> terms, string term)
        {
            if (terms != null && terms.Count > 0)
            {
                foreach (var item in terms)
                {
                    if (string.Equals(item.Text.Trim(), term.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the related terms.
        /// </summary>
        /// <param name="term">The term.</param>
        /// <param name="html">The HTML.</param>
        /// <returns>
        /// Returns related terms
        /// </returns>
        private static ICollection<string> GetRelatedTerms(string term, string html)
        {
            // Tries to find all combinations of terms
            // For eg. NJ 2005, 1 => <I>NJ</I> 2005, 1 OR NJ <b>2005</b>, 1 etc..
            var words = term.Split(" ".ToCharArray());
            if (words.Length > 4)
            {
                // LEGI-5291 - If large term comes (most due to bug in fingerprint) then regex engine sometimes hang to find pattern, to prevent it this check is added in method
                return new List<string>();
            }
            var newTerm = term;
            newTerm = Regex.Escape(newTerm);
            newTerm = newTerm.Replace(@"\ ", @"\s*[ <>biu/]*");
            var formattingRegex = "[ <>biu/]*" + newTerm + "[ <>biu/]*"; // "[ <>biu/]*NJ\s*[ <>biu/]*2005,\s*[ <>biu/]*1[ <>biu/]*"
            var regex = new Regex(formattingRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60d));
            var foundTerms = new List<string>();
            foreach (Match match in regex.Matches(html))
            {
                if (!string.IsNullOrWhiteSpace(match.Value) && IsValidTerm(match.Value))
                {
                    foundTerms.Add(match.Value);
                }
            }
            return foundTerms;
        }

        /// <summary>
        /// Determines whether the specified term is valid term.
        /// </summary>
        /// <param name="term">The term.</param>
        /// <returns>
        /// Returns <c>true</c> if the specified term is valid term; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidTerm(string term)
        {
            //If terms like, [/Artikel], [/Artikel/], [>burger wetboek 317/>] are found then return false
            if (term.Trim().StartsWith(">", StringComparison.Ordinal) || term.Trim().StartsWith("/", StringComparison.Ordinal))
            {
                return false;
            }
            if (term.Trim().EndsWith("<", StringComparison.Ordinal) || term.Trim().EndsWith("/", StringComparison.Ordinal))
            {
                return false;
            }
            if (term.Trim().Contains("<") && term.Trim().Contains(">"))
            {
                var characters = new[] { 'B', 'I', 'U' };
                foreach (var ch in characters)
                {
                    var startRegex = new Regex("<" + ch + ">", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(300));
                    var endRegex = new Regex("</" + ch + ">", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(300));
                    var startCount = startRegex.Matches(term).Count;
                    var endCount = endRegex.Matches(term).Count;
                    if (startCount != endCount)
                    {
                        return false;
                    }
                }
            }
            else
            {
                // Sometimes terms are found like Artikel317! (actual term is : Artikel 317)
                return false;
            }
            return true;
        }

        #endregion
    }
}
