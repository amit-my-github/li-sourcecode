using System.Collections.Generic;
namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Document tag request class
    /// </summary>
    public class DocumentTagRequest
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the documents identifier.
        /// </summary>
        /// <value>
        /// The documents identifier.
        /// </value>
        public ICollection<string> DocumentsId { get; set; }

        /// <summary>
        /// Gets or sets the tag items.
        /// </summary>
        /// <value>
        /// The tag items.
        /// </value>
        public List<string> TagItems { get; set; }

        /// <summary>
        /// Gets or sets the tags identifier.
        /// </summary>
        /// <value>
        /// The tags identifier.
        /// </value>
        public List<string> TagsId { get; set; }

        /// <summary>
        /// Gets or sets the unchecked tags identifier.
        /// </summary>
        /// <value>
        /// The unchecked tags identifier.
        /// </value>
        public List<string> UncheckedTagsId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
    }
}