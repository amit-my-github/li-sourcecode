using System;

namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// Library catalog information view model class
    /// </summary>
    public class LibraryCatalogInformationViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long? Id { get; set; }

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
        /// Gets or sets the book code.
        /// </summary>
        /// <value>
        /// The book code.
        /// </value>
        public string BookCode { get; set; }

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
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the place.
        /// </summary>
        /// <value>
        /// The place.
        /// </value>
        public string Place { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="LibraryCatalogInformationViewModel"/> is depot.
        /// </summary>
        /// <value>
        /// If book available in warehouse then True; otherwise, False.
        /// </value>
        public bool Depot { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to hide check in and check out.
        /// </summary>
        /// <value>
        /// True, if to hide check in and check out; otherwise, False.
        /// </value>
        public bool HideCheckInAndCheckout { get; set; }

        #endregion
    }
} 