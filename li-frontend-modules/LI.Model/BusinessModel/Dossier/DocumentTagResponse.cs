using System.Collections.Generic;
namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Document tag response class
    /// </summary>
    public class DocumentTagResponse
    {

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the dossier tag items.
        /// </summary>
        /// <value>
        /// The dossier tag items.
        /// </value>
        public List<DocumentTags> ExistingTagItems { get; set; }

        /// <summary>
        /// Gets or sets the other tag items.
        /// </summary>
        /// <value>
        /// The other tag items.
        /// </value>
        public List<DocumentTags> OtherTagItems { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}