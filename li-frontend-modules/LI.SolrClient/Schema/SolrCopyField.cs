using System;

namespace LI.SolrClient.Schema
{
    /// <summary>
    /// Solr copy field class
    /// </summary>
    public class SolrCopyField
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrCopyField"/> class.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="destination">The destination.</param>
        /// <exception cref="ArgumentNullException">
        /// source
        /// or
        /// destination
        /// </exception>
        public SolrCopyField(string source, string destination)
        {
            if (string.IsNullOrWhiteSpace(source))
                throw new ArgumentNullException(nameof(source));
            if (string.IsNullOrWhiteSpace(destination))
                throw new ArgumentNullException(nameof(destination));
            Source = source;
            Destination = destination;
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; private set; }

        /// <summary>
        /// Gets or sets the destination.
        /// </summary>
        /// <value>
        /// The destination.
        /// </value>
        public string Destination { get; private set; }

        #endregion
    }
}
