namespace LI.BusinessLayer.Integrations.Jira
{
    /// <summary>
    /// Interface for the jira issue json provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IJiraIssueJsonProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the json.
        /// </summary>
        /// <param name="jiraIssue">The jira issue.</param>
        /// <returns>
        /// Returns json
        /// </returns>
        string GetJson(JiraIssue jiraIssue);
        
        #endregion
    }
}
