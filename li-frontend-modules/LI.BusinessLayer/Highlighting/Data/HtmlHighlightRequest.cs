using System.Collections.Generic;

namespace LI.BusinessLayer.Highlighting.Data
{
    /// <summary>
    /// HTML highlight request class
    /// </summary>
    public class HtmlHighlightRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HtmlHighlightRequest"/> class.
        /// </summary>
        public HtmlHighlightRequest()
        {
            Terms = new List<Term>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the HTML.
        /// </summary>
        /// <value>
        /// The HTML.
        /// </value>
        public string Html { get; set; }

        /// <summary>
        /// Gets the terms.
        /// </summary>
        /// <value>
        /// The terms.
        /// </value>
        public ICollection<Term> Terms { get; private set; }

        /// <summary>
        /// Gets or sets the word separators.
        /// </summary>
        /// <value>
        /// The word separators.
        /// </value>
        public string WordSeparators { get; set; }

        #endregion
    }
}
