namespace LI.BusinessLayer.Integrations.Jira
{
    /// <summary>
    /// Interface for the jira manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IJiraManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Creates the issue.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="jiraIssue">The jira issue.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool CreateIssue(JiraConfiguration configuration, JiraIssue jiraIssue);

        #endregion
    }
}
