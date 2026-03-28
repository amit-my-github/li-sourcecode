using System.Collections.Generic;

namespace InternalContentMigrationTool.Data
{

    /// <summary>
    /// Internal content class
    /// </summary>
    public class InternalContent
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalContent"/> class.
        /// </summary>
        public InternalContent()
        {
            Documents = new List<Document>();            
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<Document> Documents { get;private set; }
        
        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the company internal content manager user identifier.
        /// </summary>
        /// <value>
        /// The company internal content manager user identifier.
        /// </value>
        public int? CompanyInternalContentManagerUserId { get; set; }

        #endregion
    }
}
