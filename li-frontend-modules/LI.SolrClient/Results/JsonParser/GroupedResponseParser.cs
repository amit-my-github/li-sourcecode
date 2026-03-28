using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Grouped response parser class
    /// </summary>
    public class GroupedResponseParser : ISolrResponseParser
    {
        #region Methods

        /// <summary>
        /// Parses the specified response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="schema">The schema.</param>
        /// <param name="result">The result.</param>
        public void Parse(JObject response, SolrSchema schema, SolrResult result)
        {
            if (response != null && result != null)
            {
                var responseData = response.SelectToken("grouped");
                if (responseData == null)
                    return;

                var groupedResults = new Dictionary<string, GroupedResult>();
                foreach (var prop in responseData.Children<JProperty>())
                {
                    var groupedResult = GetGroupedResult(prop.Value, schema);
                    groupedResults.Add(prop.Name, groupedResult);
                }
                result.GroupedResults = groupedResults;
            }
        }

        /// <summary>
        /// Gets the grouped result.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="schema">The schema.</param>
        /// <returns>
        /// Returns Grouped result
        /// </returns>
        private static GroupedResult GetGroupedResult(JToken response, SolrSchema schema)
        {
            var groupedResult = new GroupedResult
                {
                    Matches = response.Value<int>("matches"),
                    Ngroups = response.Value<int?>("ngroups")
                };

            var groups = response.SelectToken("groups");
            if (groups != null && groups.Any())
            {
                var groupList = new List<Group>();
                foreach (var group in groups.Children())
                {
                    var groupData = new Group
                        {
                            GroupValue = group.Value<string>("groupValue")
                        };
                    var groupDoclist = group.SelectToken("doclist");
                    if (groupDoclist != null)
                    {
                        groupData.NumberFound = groupDoclist.Value<int>("numFound");
                        groupData.Documents = ResultsResponseParser.ParseDocuments(groupDoclist, schema);
                    }
                    groupList.Add(groupData);
                }
                groupedResult.Groups = groupList;
            }
            var doclist = response.SelectToken("doclist");
            if (doclist != null)
            {
                var groupData = new Group
                    {
                        NumberFound = doclist.Value<int>("numFound"),
                        Documents = ResultsResponseParser.ParseDocuments(doclist, schema)
                    };
                groupedResult.FlatResult = groupData;
            }

            return groupedResult;
        }

        #endregion

    }
}
