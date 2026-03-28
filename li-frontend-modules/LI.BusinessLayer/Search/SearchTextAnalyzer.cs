using LI.Core.Extensions;
using LI.Core.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Search text analyzer class
    /// </summary>
    public class SearchTextAnalyzer : BusinessBase, ISearchTextAnalyzer
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchTextAnalyzer"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SearchTextAnalyzer(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
            Initialize();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the phrases.
        /// </summary>
        /// <value>
        /// The phrases.
        /// </value>
        public ICollection<string> Phrases { get; private set; }

        /// <summary>
        /// Gets or sets the words.
        /// </summary>
        /// <value>
        /// The words.
        /// </value>
        public ICollection<string> Words { get; private set; }

        /// <summary>
        /// Gets or sets the negative phrases.
        /// </summary>
        /// <value>
        /// The negative phrases.
        /// </value>
        public ICollection<string> NegativePhrases { get; private set; }

        /// <summary>
        /// Gets or sets the negative words.
        /// </summary>
        /// <value>
        /// The negative words.
        /// </value>
        public ICollection<string> NegativeWords { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Execute analysis for the specified text.
        /// </summary>
        /// <param name="text">The text.</param>
        public void Execute(string text)
        {
            Initialize();
            if(string.IsNullOrWhiteSpace(text)) return;
            text = SearchTextFormatter.ReplaceSpecialCharacters(text.Trim());

            List<string> negativeWords;
            List<string> negativePhrases;
            text = SearchTextProcessor.FilterNegativeText(text, true, out negativeWords, out negativePhrases);
            if (negativeWords.Count > 0)
            {
                NegativeWords.AddRange(negativeWords);
            }
            if (negativePhrases.Count > 0)
            {
                NegativePhrases.AddRange(negativePhrases);
            }

            var phrases = SearchTextProcessor.GetPhrases(text);
            if (phrases.Count > 0)
            {
                Phrases.AddRange(phrases);
            }
            if (!string.IsNullOrWhiteSpace(text))
            {
                var textWithoutPhrase = SearchTextProcessor.GetTextWithoutPhrases(text);
                textWithoutPhrase = SearchTextFormatter.RemoveSpecialCharactersFromWordBoundary(textWithoutPhrase);
                var words = SearchTextProcessor.GetWords(textWithoutPhrase);
                if (words.Count > 0)
                {
                    Words.AddRange(words);
                }
            }
            
        }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        private void Initialize()
        {
            Phrases = new List<string>();
            Words = new List<string>();
            NegativeWords = new List<string>();
            NegativePhrases = new List<string>();
        }
        
        #endregion
    }
}
