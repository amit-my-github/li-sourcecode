using System.Collections.Generic;

namespace LI.BusinessLayer.Integrations.Jira
{
    /// <summary>
    /// Jira issue class
    /// </summary>
    public class JiraIssue
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JiraIssue"/> class.
        /// </summary>
        public JiraIssue()
        {
            Labels = new List<string>();
            CustomFields = new List<JiraCustomField>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the project.
        /// </summary>
        /// <value>
        /// The project.
        /// </value>
        public JiraProject Project { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the type of the issue.
        /// </summary>
        /// <value>
        /// The type of the issue.
        /// </value>
        public JiraIssueType IssueType { get; set; }

        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        /// <value>
        /// The priority.
        /// </value>
        public JiraPriority Priority { get; set; }

        /// <summary>
        /// Gets or sets the labels.
        /// </summary>
        /// <value>
        /// The labels.
        /// </value>
        public ICollection<string> Labels { get; }

        /// <summary>
        /// Gets or sets the custom fields.
        /// </summary>
        /// <value>
        /// The custom fields.
        /// </value>
        public ICollection<JiraCustomField> CustomFields { get; private set; }

        #endregion
    }
}
