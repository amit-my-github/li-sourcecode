using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// Automatic complete help center results class
    /// </summary>
    public class AutoCompleteHelpCenterResults
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteHelpCenterResults"/> class.
        /// </summary>
        public AutoCompleteHelpCenterResults()
        {
            Suggestions = new List<AutoCompleteHelpCenter>();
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
        public ICollection<AutoCompleteHelpCenter> Suggestions { get; internal set; }

        #endregion

    }
}