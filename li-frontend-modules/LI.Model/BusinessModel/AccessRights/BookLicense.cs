using System;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Book license class
    /// </summary>
    public class BookLicense
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the license.
        /// </summary>
        /// <value>
        /// The license.
        /// </value>
        public int License { get; set; }

        /// <summary>
        /// Gets or sets the comp identifier.
        /// </summary>
        /// <value>
        /// The comp identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime? DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the date modified.
        /// </summary>
        /// <value>
        /// The date modified.
        /// </value>
        public DateTime? DateModified { get; set; }

        /// <summary>
        /// Gets or sets the added by.
        /// </summary>
        /// <value>
        /// The added by.
        /// </value>
        public int AddedBy { get; set; }

        /// <summary>
        /// Gets or sets the mark deleted.
        /// </summary>
        /// <value>
        /// The mark deleted.
        /// </value>
        public bool MarkDeleted { get; set; }

        /// <summary>
        /// Gets or sets the extend license.
        /// </summary>
        /// <value>
        /// The extend license.
        /// </value>
        public bool ExtendLicense { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is excluded.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is exclude for a particular user or not.
        /// </value>
        public bool IsExcluded { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

    }
}
