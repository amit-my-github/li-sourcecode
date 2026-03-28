using System.Collections.Generic;
namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier tag request class
    /// </summary>
    public class DossierTagRequest
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the tags.
        /// </summary>
        /// <value>
        /// The tags.
        /// </value>
        public ICollection<string> Tags { get; set; }

        /// <summary>
        /// Gets or sets the selected tags.
        /// </summary>
        /// <value>
        /// The selected tags.
        /// </value>
        public ICollection<int> SelectedTags { get; set; }

    }
}