using Newtonsoft.Json;

namespace LI.BusinessLayer.Integrations.Jira
{
    /// <summary>
    /// Jira priority class
    /// </summary>
    public class JiraPriority
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [JsonProperty("id", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the name. Values: Blocker, Critical, Major, Highest, High, Medium, Low, Lowest, Minor, Trivial, Undefined
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Name { get; set; }

        #endregion
    }
}
