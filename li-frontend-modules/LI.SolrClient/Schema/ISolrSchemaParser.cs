using LI.SolrClient.Configuration;

namespace LI.SolrClient.Schema
{
    /// <summary>
    /// Interface for the solr schema parser.
    /// </summary>
    public interface ISolrSchemaParser
    {
        /// <summary>
        /// Gets the schema.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Returns Solr schema
        /// </returns>
        SolrSchema GetSchema(SolrConfiguration configuration);
    }
}
