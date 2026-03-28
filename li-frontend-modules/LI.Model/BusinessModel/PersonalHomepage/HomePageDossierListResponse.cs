using System;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// HomePage dossier list response class
    /// </summary>
    public class HomepageDossierListResponse
    {
        /// <summary>
        /// Gets or sets the home page dossier identifier.
        /// </summary>
        /// <value>
        /// The home page dossier identifier.
        /// </value>
        public int HomepageDossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the last modified date.
        /// </summary>
        /// <value>
        /// The last modified date.
        /// </value>
        public DateTime? LastModifiedDate { get; set; }

        /// <summary>
        /// Gets or sets the sharing information.
        /// </summary>
        /// <value>
        /// The sharing information.
        /// </value>
        public string SharingInfo { get; set; }

        /// <summary>
        /// Gets or sets the dossier note.
        /// </summary>
        /// <value>
        /// The dossier note.
        /// </value>
        public string DossierNote { get; set; }

        /// <summary>
        /// Gets or sets the new document count.
        /// </summary>
        /// <value>
        /// The new document count.
        /// </value>
        public int? NewDocumentCount { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is pinned.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is pinned; otherwise, <c>false</c>.
        /// </value>
        public bool IsPinned { get; set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public DateTime? LastSearchDate { get; set; }

        /// <summary>
        /// Gets or sets the Modified date.
        /// </summary>
        /// <value>
        /// The Modified date.
        /// </value>
        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// Gets or sets the date created.
        /// </summary>
        /// <value>
        /// The date created.
        /// </value>
        public DateTime? DateCreated { get; set; }
    }
}
