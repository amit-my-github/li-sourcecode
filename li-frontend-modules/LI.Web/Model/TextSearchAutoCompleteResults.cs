using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// Text search automatic complete results class
    /// </summary>
    public class TextSearchAutoCompleteResults
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TextSearchAutoCompleteResults"/> class.
        /// </summary>
        public TextSearchAutoCompleteResults()
        {
            Suggestions = new List<TextSearchAutoCompleteGroup>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        [JsonProperty("query")]
        public string Query { get; set; }
        /// <summary>
        /// Gets or sets the suggestions.
        /// </summary>
        /// <value>
        /// The suggestions.
        /// </value>
        [JsonProperty("suggestions")]
        public ICollection<TextSearchAutoCompleteGroup> Suggestions { get; private set; }

        #endregion
    }
}