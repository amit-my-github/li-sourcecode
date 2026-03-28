using System;
namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Text filter data class
    /// </summary>
    [Serializable]
    public class TextFilterData
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TextFilterData"/> class.
        /// </summary>
        public TextFilterData()
        {
            SearchText = string.Empty;
            NotText = string.Empty;
            ThesaurusOption = string.Empty;
            IsExtendedSearch = false;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the not text.
        /// </summary>
        /// <value>
        /// The not text.
        /// </value>
        public string NotText { get; set; }

        /// <summary>
        /// Gets or sets the thesaurus option.
        /// </summary>
        /// <value>
        /// The thesaurus option.
        /// </value>

        public string ThesaurusOption { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is extended search.
        /// </summary>
        /// <value>
        /// true, if this instance is extended search; otherwise, false.
        /// </value>
        public bool IsExtendedSearch { get; set; }

        #endregion
    }
}