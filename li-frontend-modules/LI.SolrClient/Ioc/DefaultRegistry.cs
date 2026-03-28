using LI.SolrClient.Commands;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Results;
using LI.SolrClient.Results.JsonParser;
using LI.SolrClient.Schema;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet.FacetSerializers;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;

namespace LI.SolrClient.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            For<ISolrConnection>().Use<SolrConnection>();
            For<ISolrFieldSerializer>().Use<DefaultFieldSerializer>();
            For<ISolrQuerySerializer>().Use<DefaultQuerySerializer>();
            For<ISolrFacetSerializer>().Use<DefaultFacetSerializer>();
            For<ISolrResponseParser>().Use<DefaultResponseParser>();
            For<ISolrSchemaParser>().Use<SolrSchemaParser>();
            For<IQueryGenerator>().Use<QueryGenerator>();
            For<ISolrResultParser>().Use<JsonSolrResultParser>();
            For<ISolrCommandExecutor>().Use<SolrCommandExecutor>();
            For<ISolrQueryExecutor>().Use<SolrQueryExecutor>();
            For<ISolrSearcher>().Use<SolrSearcher>();
            For<ISolrIndexer>().Use<SolrIndexer>();
        }

        #endregion
    }
}
