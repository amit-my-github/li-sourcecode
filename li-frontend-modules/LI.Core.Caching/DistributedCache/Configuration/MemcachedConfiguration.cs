using System.Collections.Generic;

namespace LI.Core.Caching.DistributedCache.Configuration
{
    /// <summary>
    /// Memcached configuration class
    /// </summary>
    public class MemcachedConfiguration
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MemcachedConfiguration"/> class.
        /// </summary>
        public MemcachedConfiguration()
        {
            Servers = new List<HostConfiguration>();
            ConnectionTimeout = 10;
            MaxPoolSize = 20;
            KeyPrefix = string.Empty;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether enable aws elasti cache.
        /// </summary>
        /// <value>
        ///   <c>true</c> if enable aws elasti cache; otherwise, <c>false</c>.
        /// </value>
        // ReSharper disable once InconsistentNaming
        public bool EnableAWSElastiCache { get; set; }

        /// <summary>
        /// Gets or sets the elasti cache cluster.
        /// </summary>
        /// <value>
        /// The elasti cache cluster.
        /// </value>
        public HostConfiguration ElastiCacheCluster { get; set; }

        /// <summary>
        /// Gets the servers.
        /// </summary>
        /// <value>
        /// The servers.
        /// </value>
        public ICollection<HostConfiguration> Servers { get; private set; }

        /// <summary>
        /// Gets or sets the connection timeout.
        /// </summary>
        /// <value>
        /// The connection timeout.
        /// </value>
        public int ConnectionTimeout { get; set; }

        /// <summary>
        /// Gets or sets the maximum size of the pool.
        /// </summary>
        /// <value>
        /// The maximum size of the pool.
        /// </value>
        public int MaxPoolSize { get; set; }

        /// <summary>
        /// Gets or sets the key prefix.
        /// </summary>
        /// <value>
        /// The key prefix.
        /// </value>
        public string KeyPrefix { get; set; }

        #endregion
    }
}
