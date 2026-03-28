using Newtonsoft.Json;
using System;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Autocomplete author suggestion class
    /// </summary>
    [Serializable]
    public class AutoCompleteAuthorSuggestion
    {
        #region Properties

        /// <summary>
        /// Gets or sets the author.
        /// </summary>
        /// <value>
        /// The author.
        /// </value>
        [JsonProperty("AutoComplete")]
        public string Author { get; set; }

        #endregion
    }
}
