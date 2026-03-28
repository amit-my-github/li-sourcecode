using LI.SolrClient.Schema;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Interface for the solr result parser.
    /// </summary>
    public interface ISolrResultParser
    {
        #region Methods

        /// <summary>
        /// Parses the specified result string.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="schema">The schema.</param>
        /// <returns>
        /// Return solr result object
        /// </returns>
        SolrResult Parse(string result, SolrSchema schema);

        #endregion
    }
}
