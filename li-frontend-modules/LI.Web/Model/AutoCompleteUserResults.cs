using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// AutoCompleteResults
    /// </summary>
    public class AutoCompleteUserResults
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteUserResults"/> class.
        /// </summary>
        public AutoCompleteUserResults()
        {
            Suggestions = new List<AutoCompleteUser>();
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
        public ICollection<AutoCompleteUser> Suggestions { get; internal set; }

        #endregion
    }
}