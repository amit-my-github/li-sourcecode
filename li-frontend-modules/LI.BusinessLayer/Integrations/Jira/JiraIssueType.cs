using Newtonsoft.Json;

namespace LI.BusinessLayer.Integrations.Jira
{
    /// <summary>
    /// Jira issue type class
    /// </summary>
    public class JiraIssueType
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
        /// Gets or sets the name. Values: Task, Sub-task, Story, Epic, User Story, Improvement, Bug
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Name { get; set; }

        #endregion
    }
}
