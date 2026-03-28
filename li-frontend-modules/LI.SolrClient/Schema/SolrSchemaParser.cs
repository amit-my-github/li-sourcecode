using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.Caching;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace LI.SolrClient.Schema
{
    /// <summary>
    /// Solr schema parser class
    /// </summary>
    public class SolrSchemaParser : ISolrSchemaParser
    {
        #region Member variables

        /// <summary>
        /// The cache name
        /// </summary>
        private const string CacheName = "SchemaCacheStore";

        /// <summary>
        /// The solr connection
        /// </summary>
        private readonly ISolrConnection _solrConnection;

        /// <summary>
        /// The locker
        /// </summary>
        private static readonly ReaderWriterLockSlim Locker = new ReaderWriterLockSlim();

        /// <summary>
        /// The schema cache store
        /// </summary>
        private static ObjectCache _schemaCacheStore = new MemoryCache(CacheName);

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrSchemaParser"/> class.
        /// </summary>
        /// <param name="solrConnection">The solr connection.</param>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public SolrSchemaParser(ISolrConnection solrConnection)
        {
            _solrConnection = solrConnection;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the schema.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Returns Solr schema
        /// </returns>
        public SolrSchema GetSchema(SolrConfiguration configuration)
        {
            SolrSchema schema = null;
            if (configuration != null)
            {
#pragma warning disable S1075 // URIs should not be hardcoded
                var schemaUrl = configuration.Url.Trim().TrimEnd(Convert.ToChar("/", CultureInfo.InvariantCulture)) + "/" + configuration.SchemaPath;
#pragma warning restore S1075 // URIs should not be hardcoded
                var hashKey = GetHash(schemaUrl);
                Locker.EnterUpgradeableReadLock();
                try
                {
                    schema = _schemaCacheStore.Get(hashKey) as SolrSchema;
                    if (schema == null)
                    {
                        Locker.EnterWriteLock();
                        try
                        {
                            schema = ParseSchema(schemaUrl, configuration.Timeout);
                            if (schema != null)
                            {
                                _schemaCacheStore.Set(hashKey, schema, new CacheItemPolicy { AbsoluteExpiration = DateTimeOffset.Now.AddHours(24.0) });
                            }
                        }
                        finally
                        {
                            Locker.ExitWriteLock();
                        }
                    }
                }
                finally
                {
                    Locker.ExitUpgradeableReadLock();
                }
            }
            return schema;
        }

        /// <summary>
        /// Flushes the schema cache.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [ExcludeFromCodeCoverage]
        public static void FlushSchemaCache()
        {
            Locker.EnterWriteLock();
            try
            {
                _schemaCacheStore = new MemoryCache(CacheName);
            }
            finally
            {
                Locker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetHash(string url)
        {
            using (var md5 = new MD5CryptoServiceProvider())
            {
                return BitConverter.ToString(md5.ComputeHash(new UnicodeEncoding().GetBytes(url)));
            }
        }

        /// <summary>
        /// Parses the schema.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="timeout">The timeout.</param>
        /// <returns>
        /// Returns Solr schema
        /// </returns>
        private SolrSchema ParseSchema(string url, int timeout)
        {
            var responseJson = _solrConnection.GetContent(new ConnectionData {Url = url, Timeout = timeout});
            if (!string.IsNullOrWhiteSpace(responseJson))
            {
                var jsonObject = JObject.Parse(responseJson);
                var schemaObject = jsonObject.SelectToken("schema");
                if (schemaObject != null)
                {
                    var solrSchema = new SolrSchema
                        {
                            UniqueKey = schemaObject.Value<string>("uniqueKey"),
                            DefaultSearchField = schemaObject.Value<string>("defaultSearchField")
                        };
                    var solrQueryParser = schemaObject.SelectToken("solrQueryParser");
                    if (solrQueryParser != null)
                    {
                        solrSchema.DefaultOperator = solrQueryParser.Value<string>("defaultOperator");
                    }
                    ParseFieldTypes(schemaObject, solrSchema);
                    ParseFields(schemaObject, solrSchema);
                    ParseDynamicFields(schemaObject, solrSchema);
                    ParseCopyFields(schemaObject, solrSchema);
                    AddDefaultFields(solrSchema);
                    return solrSchema;
                }
            }
            return null;
        }

        /// <summary>
        /// Parses the field types.
        /// </summary>
        /// <param name="schemaObject">The schema object.</param>
        /// <param name="solrSchema">The solr schema.</param>
        private static void ParseFieldTypes(JToken schemaObject, SolrSchema solrSchema)
        {
            var fieldTypes = schemaObject.SelectToken("fieldTypes");
            if (fieldTypes == null) return;
            foreach (var fieldType in fieldTypes)
            {
                solrSchema.SolrFieldTypes.Add(new SolrFieldType(fieldType.Value<string>("name"), fieldType.Value<string>("class")));
            }
        }

        /// <summary>
        /// Parses the fields.
        /// </summary>
        /// <param name="schemaObject">The schema object.</param>
        /// <param name="solrSchema">The solr schema.</param>
        private static void ParseFields(JToken schemaObject, SolrSchema solrSchema)
        {
            var fields = schemaObject.SelectToken("fields");
            if (fields == null) return;
            foreach (var field in fields)
            {
                var fieldType = solrSchema.FindSolrFieldTypeByName(field.Value<string>("type"));
                solrSchema.SolrFields.Add(new SolrField(field.Value<string>("name"), fieldType, field.Value<bool>("multiValued"))
                    {
                        IsIndexed = field.Value<bool>("indexed"),
                        IsStored = field.Value<bool>("stored"),
                        IsRequired = field.Value<bool>("required"),
                        IsDocValues = field.Value<bool>("docValues")
                    });
            }
        }

        /// <summary>
        /// Parses the dynamic fields.
        /// </summary>
        /// <param name="schemaObject">The schema object.</param>
        /// <param name="solrSchema">The solr schema.</param>
        private static void ParseDynamicFields(JToken schemaObject, SolrSchema solrSchema)
        {
            var dynamicFields = schemaObject.SelectToken("dynamicFields");
            if (dynamicFields == null) return;
            foreach (var field in dynamicFields)
            {
                var fieldType = solrSchema.FindSolrFieldTypeByName(field.Value<string>("type"));
                solrSchema.SolrDynamicFields.Add(new SolrField(field.Value<string>("name"), fieldType, field.Value<bool>("multiValued"))
                    {
                        IsIndexed = field.Value<bool>("indexed"),
                        IsStored = field.Value<bool>("stored"),
                        IsRequired = field.Value<bool>("required"),
                        IsDocValues = field.Value<bool>("docValues")
                    });
            }
        }

        /// <summary>
        /// Parses the copy fields.
        /// </summary>
        /// <param name="schemaObject">The schema object.</param>
        /// <param name="solrSchema">The solr schema.</param>
        private static void ParseCopyFields(JToken schemaObject, SolrSchema solrSchema)
        {
            var copyFields = schemaObject.SelectToken("copyFields");
            if (copyFields == null) return;
            foreach (var field in copyFields)
            {
                solrSchema.SolrCopyFields.Add(new SolrCopyField(field.Value<string>("source"), field.Value<string>("dest")));
            }
        }

        /// <summary>
        /// Adds the default fields.
        /// </summary>
        /// <param name="solrSchema">The solr schema.</param>
        private static void AddDefaultFields(SolrSchema solrSchema)
        {
            if (solrSchema.FindSolrFieldByName("score") == null)
            {
                var scoreType = new SolrFieldType("score_type", SolrBaseFieldType.TrieFloatField);
                solrSchema.SolrFieldTypes.Add(scoreType);
                solrSchema.SolrFields.Add(new SolrField("score", scoreType, false)
                {
                    IsIndexed = true,
                    IsStored = true
                });
            }
        }

        #endregion

    }
}
