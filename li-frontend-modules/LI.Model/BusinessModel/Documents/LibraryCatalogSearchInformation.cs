using System;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Library catalog search information.
    /// </summary>
    public class LibraryCatalogSearchInformation
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the place code.
        /// </summary>
        /// <value>
        /// The place code.
        /// </value>
        public string PlaceCode { get; set; }

        /// <summary>
        /// Gets or sets the material.
        /// </summary>
        /// <value>
        /// The material.
        /// </value>
        public string Material { get; set; }

        /// <summary>
        /// Gets or sets the location.
        /// </summary>
        /// <value>
        /// The location.
        /// </value>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the place.
        /// </summary>
        /// <value>
        /// The place.
        /// </value>
        public string Place { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the borrowed on.
        /// </summary>
        /// <value>
        /// The borrowed on.
        /// </value>
        public DateTime? BorrowedOn { get; set; }

        /// <summary>
        /// Gets or sets the borrowed by user identifier.
        /// </summary>
        /// <value>
        /// The borrowed by user identifier.
        /// </value>
        public int? BorrowedByUserId { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }    

        #endregion
    }
}
