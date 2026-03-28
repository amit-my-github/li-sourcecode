using System.Collections.Generic;

namespace LI.LibraryCatalogImporter.Mapping.BibisMappingData
{
    /// <summary>
    /// Custom Mapping Class
    /// </summary>
    public class CustomMapping
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomMapping"/> class.
        /// </summary>
        public CustomMapping()
        {
            DocumentTypes = new List<DocumentTypeMapping>();
            Publishers = new List<PublisherMapping>();
            Jurisdictions = new List<JurisdictionMapping>();
            Materials = new List<DocumentTypeMapping>();
            Topics = new List<TopicMapping>();
        }
        /// <summary>
        /// Gets or sets the document type mappings.
        /// </summary>
        /// <value>
        /// The document type mappings.
        /// </value>
        public ICollection<DocumentTypeMapping> DocumentTypes { get; private set; }

        /// <summary>
        /// Gets or sets the publisher mappings.
        /// </summary>
        /// <value>
        /// The publisher mappings.
        /// </value>
        public ICollection<PublisherMapping> Publishers { get; private set; }

        /// <summary>
        /// Gets or sets the jurisdiction mappings.
        /// </summary>
        /// <value>
        /// The jurisdiction mappings.
        /// </value>
        public ICollection<JurisdictionMapping> Jurisdictions { get; private set; }

        /// <summary>
        /// Gets the materials.
        /// </summary>
        /// <value>
        /// The materials.
        /// </value>
        public ICollection<DocumentTypeMapping> Materials { get; private set; }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        public ICollection<TopicMapping> Topics { get; private set; }
    }
}