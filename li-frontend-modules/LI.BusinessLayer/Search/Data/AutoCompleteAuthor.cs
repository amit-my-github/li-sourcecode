using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Autocomplete author class
    /// </summary>
    [Serializable]
    public class AutoCompleteAuthor
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteAuthor"/> class.
        /// </summary>
        public AutoCompleteAuthor()
        {
            AutoCompleteAuthorSuggestions = new List<AutoCompleteAuthorSuggestion>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [JsonProperty("groupValue")]
        public string Name { get; set; }

        /// <summary>
        /// Gets the autocomplete author suggestions.
        /// </summary>
        /// <value>
        /// The autocomplete author suggestions.
        /// </value>
        [JsonProperty("result")]
        public ICollection<AutoCompleteAuthorSuggestion> AutoCompleteAuthorSuggestions { get; private set; }

        #endregion
    }
}


