using Newtonsoft.Json;
using System;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Auto complete suggestion class
    /// </summary>
    [Serializable]
    public class AutoCompleteSuggestion
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [JsonProperty("ID")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the suggestion.
        /// </summary>
        /// <value>
        /// The suggestion.
        /// </value>
        [JsonProperty("AutoComplete")]
        public string Suggestion { get; set; }
        
        /// <summary>
        /// Gets or sets the search behavior.
        /// </summary>
        /// <value>
        /// The search behavior.
        /// </value>
        [JsonProperty("SearchBehavior")]
        public string SearchBehavior { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        [JsonProperty("SourceID")]
        public string SourceId { get; set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        [JsonProperty("SourceType")]
        public string SourceType { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [JsonProperty("URL")]
        public string Url { get; set; }

        #endregion
    }
}
