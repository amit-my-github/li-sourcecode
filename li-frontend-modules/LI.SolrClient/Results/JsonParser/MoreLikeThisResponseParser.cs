using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// More like this response parser class
    /// </summary>
    /// <seealso cref="ISolrResponseParser" />
    public class MoreLikeThisResponseParser : ISolrResponseParser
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
                var interestingTerms = ParseInterestingTerms(response);
                if (interestingTerms != null && interestingTerms.Count > 0)
                {
                    ((List<InterestingTerm>)result.InterestingTerms).AddRange(interestingTerms);
                }
                ParseMatch(response, schema, result);
            }
        }
        
        /// <summary>
        /// Parses the interesting terms.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>Returns interesting terms</returns>
        private static IList<InterestingTerm> ParseInterestingTerms(JObject response)
        {
            var interestingTerms = new List<InterestingTerm>();
            var interestingTermsToken = response.SelectToken("interestingTerms");
            if (interestingTermsToken != null)
            {
                foreach (var interestingTermNode in interestingTermsToken.Children())
                {
                    if (interestingTermNode.GetType() == typeof (JArray))
                    {
                        interestingTerms.Add(new InterestingTerm {Term = interestingTermNode.First.Value<string>(), Boost = interestingTermNode.First.Next.Value<double>()});
                    }
                    else if (interestingTermNode.GetType() == typeof (JValue))
                    {
                        interestingTerms.Add(new InterestingTerm {Term = interestingTermNode.Value<string>()});
                    }
                }
            }
            return interestingTerms;
        }

        /// <summary>
        /// Parses the match.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="schema">The schema.</param>
        /// <param name="result">The result.</param>
        private static void ParseMatch(JObject response, SolrSchema schema, SolrResult result)
        {
            var matchData = response.SelectToken("match");
            if (matchData != null)
            {
                result.MoreLikeThisMatch = new MoreLikeThisMatchResult
                {
                    NumberFound = matchData.Value<int>("numFound")
                };
                var documents = ResultsResponseParser.ParseDocuments(matchData, schema);
                if (documents != null && documents.Count > 0)
                {
                    ((List<SolrDocument>) result.MoreLikeThisMatch.Documents).AddRange(documents);
                }
            }
        }

        #endregion
    }
}
