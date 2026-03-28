using Swashbuckle.Swagger;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Http.Description;

namespace LI.WebApi.Core.Filters
{
    /// <summary>
    /// Swagger cleanup document filter class
    /// </summary>
    /// <seealso cref="IDocumentFilter" />
    public class SwaggerCleanupDocumentFilter : IDocumentFilter
    {
        #region Member variables

        /// <summary>
        /// The paths
        /// </summary>
        private readonly List<string> _paths = new List<string>
        {
            "v1/",
            "v2/",
            "viewlog",
            "health"
        };

        /// <summary>
        /// The definitions
        /// </summary>
        private readonly List<string> _definitions = new List<string>
        {
            "AlertRequest",
            "AlertViewsRequest",
            "AlertReplayRequest",
            "SearchRequest",
            "SourceListRequest",
            "LibrarySourceRequest",
            "HealthStatusResponse",
            "HealthInformation"
        };

        #endregion

        #region Methods

        /// <summary>
        /// Applies the specified swagger document.
        /// </summary>
        /// <param name="swaggerDoc">The swagger document.</param>
        /// <param name="schemaRegistry">The schema registry.</param>
        /// <param name="apiExplorer">The API explorer.</param>
        public void Apply(SwaggerDocument swaggerDoc, SchemaRegistry schemaRegistry, IApiExplorer apiExplorer)
        {
            if (swaggerDoc != null && swaggerDoc.paths.Count > 0)
            {
                foreach (var path in _paths)
                {
                    var items = swaggerDoc.paths.Where(x => x.Key.StartsWith("/" + path, StringComparison.OrdinalIgnoreCase)).Select(x => x).ToList();
                    if (items.Count > 0)
                    {
                        foreach (var item in items)
                        {
                            swaggerDoc.paths.Remove(item);
                        }
                    }
                }
                var operationIds = new Dictionary<string, int>();
                foreach (var path in swaggerDoc.paths)
                {
                    var operationId = path.Value.get.operationId;
                    if (operationIds.ContainsKey(path.Value.get.operationId))
                    {
                        operationIds[operationId] = operationIds[operationId] + 1;
                        path.Value.get.operationId = operationId + operationIds[operationId].ToString(CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        operationIds.Add(operationId, 0);
                    }
                }
            }
            FilterSchemaRegistry(schemaRegistry);
            FilterApiExplorer(apiExplorer);
        }

        /// <summary>
        /// Filters the API explorer.
        /// </summary>
        /// <param name="apiExplorer">The API explorer.</param>
        private void FilterApiExplorer(IApiExplorer apiExplorer)
        {
            if (apiExplorer != null && apiExplorer.ApiDescriptions.Count > 0)
            {
                foreach (var path in _paths)
                {
                    var items = apiExplorer.ApiDescriptions.Where(x => x.RelativePath.StartsWith(path, StringComparison.OrdinalIgnoreCase)).Select(x => x).ToList();
                    if (items.Count > 0)
                    {
                        foreach (var item in items)
                        {
                            apiExplorer.ApiDescriptions.Remove(item);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Filters the schema registry.
        /// </summary>
        /// <param name="schemaRegistry">The schema registry.</param>
        private void FilterSchemaRegistry(SchemaRegistry schemaRegistry)
        {
            if (schemaRegistry != null && schemaRegistry.Definitions.Count > 0)
            {
                var items = schemaRegistry.Definitions.Where(x => _definitions.Contains(x.Key, StringComparer.OrdinalIgnoreCase)).Select(x => x).ToList();
                if (items.Count > 0)
                {
                    foreach (var item in items)
                    {
                        schemaRegistry.Definitions.Remove(item);
                    }
                }
            }
        }

        #endregion
    }
}