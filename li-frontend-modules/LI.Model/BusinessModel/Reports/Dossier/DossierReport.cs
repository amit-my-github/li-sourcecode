using System;
namespace LI.Model.BusinessModel.Reports.Dossier
{
    /// <summary>
    /// Dossier class
    /// </summary>
    public class DossierReport
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long? Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the owner.
        /// </summary>
        /// <value>
        /// The owner.
        /// </value>
        public string Owner { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public string SharingType { get; set; }

        /// <summary>
        /// Gets or sets the shared user count.
        /// </summary>
        /// <value>
        /// The shared user count.
        /// </value>
        public int? SharedUserCount { get; set; }

        /// <summary>
        /// Gets or sets the last changed date.
        /// </summary>
        /// <value>
        /// The last changed date.
        /// </value>
        public DateTime? LastChangedDate { get; set; }

        /// <summary>
        /// Gets or sets the total documents.
        /// </summary>
        /// <value>
        /// The total documents.
        /// </value>
        public int TotalDocuments { get; set; }

        /// <summary>
        /// Gets or sets the parent newsletter identifier.
        /// </summary>
        /// <value>
        /// The parent newsletter identifier.
        /// </value>
        public long? ParentNewsletterId { get; set; }
    }
}
