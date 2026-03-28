using System;

namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Library Catalog BorrowResponse class.
    /// </summary>
    public class LibraryCatalogBorrowResponse
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long? Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether book is taken current user.
        /// </summary>
        /// <value>
        ///   true ,if book is taken current user otherwise, false.
        /// </value>
        public bool BookIsTakenCurrentUser { get; set; }

        /// <summary>
        /// Gets or sets the borrowed on.
        /// </summary>
        /// <value>
        /// The borrowed on.
        /// </value>
        public DateTime? BorrowedOn { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is borrow.
        /// </summary>
        /// <value>
        ///   true, if this instance is borrow; otherwise,false.
        /// </value>
        public bool IsBorrow { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }
    }
}
