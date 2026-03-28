using System.Collections.Generic;
using Newtonsoft.Json;

namespace LI.Web.Model
{
    /// <summary>
    /// AutocompleteResultsAdvance class
    /// </summary>
    public class AutoCompleteResultsAdvance
    {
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
        public List<AutoCompleteSuggestion> Suggestions { get; set; }
    }
}