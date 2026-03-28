using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// Text search auto complete group class
    /// </summary>
    public class TextSearchAutoCompleteGroup
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TextSearchAutoCompleteGroup"/> class.
        /// </summary>
        public TextSearchAutoCompleteGroup()
        {
            AutoCompleteSuggestions = new List<TextSearchAutoCompleteSuggestion>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the auto complete suggestions.
        /// </summary>
        /// <value>
        /// The auto complete suggestions.
        /// </value>
        public ICollection<TextSearchAutoCompleteSuggestion> AutoCompleteSuggestions { get; private set; }

        #endregion
    }
}