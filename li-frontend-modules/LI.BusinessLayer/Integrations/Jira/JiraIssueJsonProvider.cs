using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Integrations.Jira
{
    /// <summary>
    /// Jira issue json provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IJiraIssueJsonProvider" />
    public class JiraIssueJsonProvider : BusinessBase, IJiraIssueJsonProvider
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JiraIssueJsonProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public JiraIssueJsonProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the json.
        /// </summary>
        /// <param name="jiraIssue">The jira issue.</param>
        /// <returns>
        /// Returns json
        /// </returns>
        public string GetJson(JiraIssue jiraIssue)
        {
            string json = null;
            if (jiraIssue != null)
            {
                var fields = new JObject
                {
                    new JProperty("summary", jiraIssue.Summary)
                };
                if (!string.IsNullOrWhiteSpace(jiraIssue.Description))
                {
                    fields.Add(new JProperty("description", jiraIssue.Description));
                }
                if (jiraIssue.Project != null)
                {
                    fields.Add(new JProperty("project", JObject.FromObject(jiraIssue.Project)));
                }
                if (jiraIssue.IssueType != null)
                {
                    fields.Add(new JProperty("issuetype", JObject.FromObject(jiraIssue.IssueType)));
                }
                if (jiraIssue.Priority != null)
                {
                    fields.Add(new JProperty("priority", JObject.FromObject(jiraIssue.Priority)));
                }
                if (jiraIssue.Labels != null && jiraIssue.Labels.Count > 0)
                {
                    fields.Add(new JProperty("labels", new JArray(jiraIssue.Labels)));
                }
                AddCustomField(fields, jiraIssue.CustomFields);
                var issue = new JObject(new JProperty("fields", fields));
                json = issue.ToString(Formatting.None);
            }
            return json;
        }

        /// <summary>
        /// Adds the custom field.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="customFields">The custom fields.</param>
        private static void AddCustomField(JObject fields, ICollection<JiraCustomField> customFields)
        {
            if (customFields != null && customFields.Count > 0)
            {
                foreach (var customField in customFields)
                {
                    if (!string.IsNullOrWhiteSpace(customField.Name))
                    {
                        if (!string.IsNullOrWhiteSpace(customField.StringValue))
                        {
                            fields.Add(new JProperty(customField.Name, customField.StringValue));
                        }
                        else if (customField.Value != null)
                        {
                            fields.Add(new JProperty(customField.Name, JObject.FromObject(customField.Value)));
                        }
                        else if (customField.Values != null && customField.Values.Count > 0)
                        {
                            fields.Add(new JProperty(customField.Name, new JArray(customField.Values.Select(JObject.FromObject).ToList())));
                        }
                    }
                }
            }
        }

        #endregion
    }
}
